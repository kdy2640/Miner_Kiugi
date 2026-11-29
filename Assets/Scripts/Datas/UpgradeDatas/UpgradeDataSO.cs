using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class UpgradeLevelCost
{
    [SerializeField, Min(0)] private int currencyPrice;
    [SerializeField, Min(0)] private int diamondPrice;

    public int CurrencyPrice => currencyPrice;
    public int DiamondPrice => diamondPrice;
}

/// <summary>
/// 업그레이드 노드가 공통으로 사용하는 데이터입니다.
/// </summary>
public abstract class UpgradeDataSO : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField] private string displayName;
    [SerializeField] private Sprite displayIcon;
    [SerializeField] private bool keepOnRebirth;

    [SerializeField] private List<UpgradeLevelCost> levelCosts = new();

    public string Id => id;
    public string DisplayName => displayName;
    public Sprite DisplayIcon => displayIcon;
    public bool KeepOnRebirth => keepOnRebirth;
    public int MaxLevel => levelCosts.Count;

    public UpgradeLevelCost GetLevelCost(int targetLevel) => levelCosts[targetLevel - 1];
}
