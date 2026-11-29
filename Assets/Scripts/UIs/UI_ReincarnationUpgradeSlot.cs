using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UI_ReincarnationUpgradeSlot : MonoBehaviour
{
    [SerializeField] private WeaponUpgradeDataSO data;

    private UpgradeManager upgrade;
    private StockManager stock;
    private Button upgradeButton;
    private TextMeshProUGUI nameText;
    private TextMeshProUGUI levelText;
    private TextMeshProUGUI valueText;
    private TextMeshProUGUI costText;

    private void Awake()
    {
        upgradeButton = transform.Find("UpgradeButton").GetComponent<Button>();
        nameText = transform.Find("Info/NameText").GetComponent<TextMeshProUGUI>();
        levelText = transform.Find("LevelText").GetComponent<TextMeshProUGUI>();
        valueText = transform.Find("Info/ValueChangeText").GetComponent<TextMeshProUGUI>();
        costText = transform.Find("UpgradeButton/Cost/AmountText").GetComponent<TextMeshProUGUI>();
        upgradeButton.onClick.AddListener(OnClickUpgrade);
    }

    private void Start()
    {
        upgrade = GameManager.Instance.Upgrade;
        stock = GameManager.Instance.StockManager;
        upgrade.SubscribeUpgradeChanged(Refresh);
        stock.SubscribeStockDataChange(Refresh);
        Refresh();
    }

    private void OnClickUpgrade()
    {
        upgrade.TryUpgrade(data);
        Refresh();
    }

    private void Refresh()
    {
        float current;
        string statName;
        switch (data.WeaponType)
        {
            case WeaponType.Drill:
                nameText.text = "<sprite name=\"drill\"> 드릴 관통 강화";
                current = upgrade.RuntimeStat.Drill.PenetrationCount;
                statName = "관통";
                break;
            case WeaponType.Lightning:
                nameText.text = "<sprite name=\"zap\"> 번개 분기 강화";
                current = upgrade.RuntimeStat.Lightning.BranchCount;
                statName = "분기";
                break;
            case WeaponType.Missile:
                nameText.text = "<sprite name=\"rocket\"> 미사일 폭발 강화";
                current = upgrade.RuntimeStat.Missile.ExplosionRadius;
                statName = "반경";
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(data.WeaponType));
        }

        int level = upgrade.GetState(data).level;
        levelText.text = $"Lv. {level}";
        UpgradeAvailability availability = upgrade.GetUpgradeAvailability(data);
        bool isMaxLevel = availability == UpgradeAvailability.MaxLevel;
        upgradeButton.interactable = availability == UpgradeAvailability.Available;
        valueText.text = isMaxLevel
            ? $"{statName} {current:0.##} (MAX)"
            : $"{statName} {current:0.##} → {current + data.StatModifiers[0].value:0.##}";
        costText.text = isMaxLevel
            ? "MAX"
            : $"<sprite name=\"gem\"> {data.GetLevelCost(level + 1).DiamondPrice:N0}";
    }

    private void OnDestroy()
    {
        upgrade.UnsubscribeUpgradeChanged(Refresh);
        stock.UnsubscribeStockDataChange(Refresh);
    }
}
