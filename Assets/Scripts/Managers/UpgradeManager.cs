using System;
using System.Collections.Generic;
using UnityEngine;

public enum UpgradeAvailability
{
    Available,
    InvalidData,
    MaxLevel,
    InsufficientCurrency,
    InsufficientDiamond
}

public sealed class UpgradeManager : MonoBehaviour
{
    [SerializeField] private UpgradeDataSO startingUpgrade;
    [SerializeField] private List<UpgradeState> upgradeStates = new();
    [SerializeField] private RuntimeStat runtimeStat = new();

    private readonly Dictionary<string, UpgradeState> upgradeStateMap = new();
    private readonly StatCalculator statCalculator = new();
    private StockManager stockManager;
    private Action onUpgradeChanged;

    public RuntimeStat RuntimeStat => runtimeStat;

    private void Awake()
    {
        stockManager = GetComponent<StockManager>();
        upgradeStateMap.Clear();
        foreach (UpgradeState state in upgradeStates)
            upgradeStateMap.Add(state.data.Id, state);
        RefreshRuntimeData();
    }

    public UpgradeState GetState(UpgradeDataSO data)
    {
        if (data == null || string.IsNullOrEmpty(data.Id))
            return null;

        if (upgradeStateMap.TryGetValue(data.Id, out UpgradeState state))
        {
            if (state.data != data)
            {
                Debug.LogError($"UpgradeDataSO의 ID가 중복됩니다: {data.Id}");
                return null;
            }

            return state;
        }

        state = new UpgradeState { data = data, level = 0 };
        upgradeStates.Add(state);
        upgradeStateMap.Add(data.Id, state);
        return state;
    }

    public bool HasState(UpgradeDataSO data)
    {
        return data != null && !string.IsNullOrEmpty(data.Id)
            && upgradeStateMap.TryGetValue(data.Id, out UpgradeState state)
            && state.data == data;
    }

    public bool IsMaxLevel(UpgradeState state)
    {
        return state != null && state.data != null && state.level >= state.data.MaxLevel;
    }

    public UpgradeAvailability GetUpgradeAvailability(UpgradeDataSO data)
    {
        if (data == null || string.IsNullOrEmpty(data.Id))
            return UpgradeAvailability.InvalidData;

        int level = 0;
        if (upgradeStateMap.TryGetValue(data.Id, out UpgradeState state))
        {
            if (state.data != data)
                return UpgradeAvailability.InvalidData;
            level = state.level;
        }

        if (level >= data.MaxLevel)
            return UpgradeAvailability.MaxLevel;

        UpgradeLevelCost cost = data.GetLevelCost(level + 1);
        if (cost.CurrencyPrice < 0 || cost.DiamondPrice < 0)
            return UpgradeAvailability.InvalidData;
        if (!stockManager.CanConsumeCurrency(cost.CurrencyPrice))
            return UpgradeAvailability.InsufficientCurrency;
        if (!stockManager.CanConsumeDiamond(cost.DiamondPrice))
            return UpgradeAvailability.InsufficientDiamond;

        return UpgradeAvailability.Available;
    }

    public bool CanUpgrade(UpgradeDataSO data)
    {
        return GetUpgradeAvailability(data) == UpgradeAvailability.Available;
    }

    public bool TryUpgrade(UpgradeDataSO data)
    {
        if (!CanUpgrade(data))
            return false;

        UpgradeState state = GetState(data);
        UpgradeLevelCost cost = data.GetLevelCost(state.level + 1);
        // 재고 변경 알림에서도 강화된 레벨과 스탯을 읽을 수 있도록 먼저 반영한다.
        state.level++;
        RefreshRuntimeData();
        if (!stockManager.TryConsumeCost(cost.CurrencyPrice, cost.DiamondPrice))
        {
            state.level--;
            RefreshRuntimeData();
            return false;
        }

        GameManager.Instance.Utility.Audio.PlaySFX(SFXType.Hub_Upgrade);
        onUpgradeChanged?.Invoke();
        return true;
    }

    private void RefreshRuntimeData()
    {
        runtimeStat = statCalculator.Calculate(upgradeStates);
    }

    public void SubscribeUpgradeChanged(Action callback)
    {
        onUpgradeChanged += callback;
    }

    public void UnsubscribeUpgradeChanged(Action callback)
    {
        onUpgradeChanged -= callback;
    }

    public List<UpgradeSaveData> CreateUpgradeSaveData()
    {
        List<UpgradeSaveData> saveData = new();
        foreach (UpgradeState state in upgradeStates)
            saveData.Add(new UpgradeSaveData(state.data.Id, state.level));
        return saveData;
    }

    public void LoadUpgradeSaveData(List<UpgradeSaveData> saveData)
    {
        upgradeStates.Clear();
        upgradeStateMap.Clear();
        if (saveData != null)
        {
            foreach (UpgradeSaveData savedState in saveData)
            {
                if (savedState == null || string.IsNullOrEmpty(savedState.id))
                    continue;

                UpgradeDataSO data = UpgradeDataLoader.GetData(savedState.id);
                if (data == null)
                    continue;

                UpgradeState state = GetState(data);
                state.level = Mathf.Clamp(savedState.level, 0, data.MaxLevel);
            }
        }

        UpgradeState startingState = GetState(startingUpgrade);
        startingState.level = Mathf.Max(1, startingState.level);
        RefreshRuntimeData();
        onUpgradeChanged?.Invoke();
    }

    public void ResetForRebirth()
    {
        foreach (UpgradeState state in upgradeStates)
        {
            if (!state.data.KeepOnRebirth)
                state.level = 0;
        }

        UpgradeState startingState = GetState(startingUpgrade);
        startingState.level = Mathf.Max(1, startingState.level);
        RefreshRuntimeData();
        onUpgradeChanged?.Invoke();
    }

    public void ResetUpgradeSaveData()
    {
        upgradeStates.Clear();
        upgradeStateMap.Clear();
        GetState(startingUpgrade).level = 1;
        RefreshRuntimeData();
        onUpgradeChanged?.Invoke();
    }
}
