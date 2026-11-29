using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UI_WeaponSlot : MonoBehaviour
{
    [SerializeField] private WeaponUpgradeDataSO data;

    private UpgradeManager upgrade;
    private StockManager stock;
    private SkillResolver skills;
    private bool subscribed;
    private Button upgradeButton;
    private TextMeshProUGUI nameText;
    private TextMeshProUGUI levelText;
    private TextMeshProUGUI damageText;
    private TextMeshProUGUI attackSpeedText;
    private TextMeshProUGUI costText;
    private RectTransform progressFill;

    private void Awake()
    {
        upgradeButton = transform.Find("UpgradeButton").GetComponent<Button>();
        nameText = transform.Find("Info/NameText").GetComponent<TextMeshProUGUI>();
        levelText = transform.Find("Info/LevelText").GetComponent<TextMeshProUGUI>();
        damageText = transform.Find("Info/DamageText").GetComponent<TextMeshProUGUI>();
        attackSpeedText = transform.Find("Info/AttackSpeedText").GetComponent<TextMeshProUGUI>();
        costText = transform.Find("UpgradeButton/Cost/AmountText").GetComponent<TextMeshProUGUI>();
        progressFill = (RectTransform)transform.Find("Info/ProgressBar/Fill");
        upgradeButton.onClick.AddListener(OnClickUpgrade);
    }

    private void Start()
    {
        upgrade = GameManager.Instance.Upgrade;
        stock = GameManager.Instance.StockManager;
        skills = FindFirstObjectByType<SkillResolver>();
        upgrade.SubscribeUpgradeChanged(Refresh);
        stock.SubscribeStockDataChange(Refresh);
        skills.SubscribeChanged(Refresh);
        subscribed = true;
        Refresh();
    }

    private void OnClickUpgrade()
    {
        upgrade.TryUpgrade(data);
        Refresh();
    }

    private void Refresh()
    {
        WeaponStat stat;
        switch (data.WeaponType)
        {
            case WeaponType.Drill:
                nameText.text = "<sprite name=\"drill\"> 드릴";
                stat = upgrade.RuntimeStat.Drill;
                break;
            case WeaponType.Lightning:
                nameText.text = "<sprite name=\"zap\"> 번개";
                stat = upgrade.RuntimeStat.Lightning;
                break;
            case WeaponType.Missile:
                nameText.text = "<sprite name=\"rocket\"> 미사일";
                stat = upgrade.RuntimeStat.Missile;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(data.WeaponType));
        }

        int level = upgrade.GetState(data).level;
        levelText.text = $"Lv. {level}";
        damageText.text = $"데미지 {stat.AttackDamage * skills.DamageMultiplier:0.##}";
        attackSpeedText.text = $"공격속도 {stat.AttackSpeed * skills.AttackSpeedMultiplier:0.##}회/초";
        progressFill.anchorMax = new Vector2((float)level / data.MaxLevel, 1f);

        UpgradeAvailability availability = upgrade.GetUpgradeAvailability(data);
        upgradeButton.interactable = availability == UpgradeAvailability.Available;
        costText.text = availability == UpgradeAvailability.MaxLevel
            ? "MAX"
            : $"<sprite name=\"coins\"> {data.GetLevelCost(level + 1).CurrencyPrice:N0}";
    }

    private void OnDestroy()
    {
        if (!subscribed)
            return;

        upgrade.UnsubscribeUpgradeChanged(Refresh);
        stock.UnsubscribeStockDataChange(Refresh);
        skills.UnsubscribeChanged(Refresh);
    }
}
