using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UI_Skill : UI_Base
{
    private enum Buttons
    {
        DamageBoostSlot,
        AttackSpeedBoostSlot,
        PurchaseButton,
        UpgradeButton
    }

    private enum Texts
    {
        SkillDescriptionText,
        PurchaseCostText,
        UpgradeCostText,
        DamageBoostNameText,
        AttackSpeedBoostNameText,
        DamageBoostLevelText,
        AttackSpeedBoostLevelText,
        DamageBoostEquippedNameText,
        AttackSpeedBoostEquippedNameText,
        CurrentManaText
    }

    private enum GameObjects
    {
        DamageBoostEquippedIcon,
        AttackSpeedBoostEquippedIcon,
        DamageBoostRegisteredBadge,
        AttackSpeedBoostRegisteredBadge
    }

    [SerializeField] private SkillUpgradeDataSO damageBoost;
    [SerializeField] private SkillUpgradeDataSO attackSpeedBoost;

    private UpgradeManager upgrade;
    private StockManager stock;
    private SkillResolver skills;
    private SkillUpgradeDataSO selectedData;
    private bool subscribed;
    private readonly ColorBlock[] slotColors = new ColorBlock[2];

    protected override void OnInit()
    {
        Bind<Button>(typeof(Buttons));
        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<GameObject>(typeof(GameObjects));
        for (int i = 0; i < slotColors.Length; i++)
            slotColors[i] = GetButton(i).colors;

        GetButton((int)Buttons.DamageBoostSlot).onClick.AddListener(
            () => SelectSkill(SkillType.DamageBoost));
        GetButton((int)Buttons.AttackSpeedBoostSlot).onClick.AddListener(
            () => SelectSkill(SkillType.AttackSpeedBoost));
        GetButton((int)Buttons.PurchaseButton).onClick.AddListener(OnClickPurchase);
        GetButton((int)Buttons.UpgradeButton).onClick.AddListener(OnClickUpgrade);
    }

    private void Start()
    {
        upgrade = GameManager.Instance.Upgrade;
        stock = GameManager.Instance.StockManager;
        skills = FindFirstObjectByType<SkillResolver>();
        upgrade.SubscribeUpgradeChanged(Refresh);
        stock.SubscribeStockDataChange(Refresh);
        subscribed = true;
        SelectSkill(SkillType.DamageBoost);
    }

    private void Update()
    {
        GetTextMeshPro((int)Texts.CurrentManaText).text =
            $"현재 마나 {Mathf.FloorToInt(skills.CurrentMana)}/{skills.MaxMana:0}";
    }

    private void SelectSkill(SkillType type)
    {
        selectedData = type switch
        {
            SkillType.DamageBoost => damageBoost,
            SkillType.AttackSpeedBoost => attackSpeedBoost,
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };

        for (int i = 0; i < slotColors.Length; i++)
        {
            ColorBlock colors = slotColors[i];
            if (i == (int)type)
            {
                Color selectedColor = new Color32(73, 138, 177, 255);
                colors.normalColor = selectedColor;
                colors.highlightedColor = Color.Lerp(selectedColor, Color.white, 0.15f);
                colors.selectedColor = selectedColor;
            }
            GetButton(i).colors = colors;
        }

        Refresh();
    }

    private void OnClickPurchase()
    {
        if (upgrade.GetState(selectedData).level != 0)
            return;

        upgrade.TryUpgrade(selectedData);
        Refresh();
    }

    private void OnClickUpgrade()
    {
        if (upgrade.GetState(selectedData).level == 0)
            return;

        upgrade.TryUpgrade(selectedData);
        Refresh();
    }

    private void Refresh()
    {
        bool damageUnlocked = upgrade.GetState(damageBoost).level > 0;
        bool speedUnlocked = upgrade.GetState(attackSpeedBoost).level > 0;
        GetGameObject((int)GameObjects.DamageBoostEquippedIcon).SetActive(damageUnlocked);
        GetGameObject((int)GameObjects.AttackSpeedBoostEquippedIcon).SetActive(speedUnlocked);
        GetGameObject((int)GameObjects.DamageBoostRegisteredBadge).SetActive(damageUnlocked);
        GetGameObject((int)GameObjects.AttackSpeedBoostRegisteredBadge).SetActive(speedUnlocked);
        GetTextMeshPro((int)Texts.DamageBoostEquippedNameText).text = damageUnlocked ? "데미지" : "미등록";
        GetTextMeshPro((int)Texts.AttackSpeedBoostEquippedNameText).text = speedUnlocked ? "공속" : "미등록";
        GetTextMeshPro((int)Texts.DamageBoostNameText).text = damageBoost.DisplayName.Replace(" ", "\n");
        GetTextMeshPro((int)Texts.AttackSpeedBoostNameText).text = attackSpeedBoost.DisplayName.Replace(" ", "\n");
        GetTextMeshPro((int)Texts.DamageBoostLevelText).text = $"Lv. {upgrade.GetState(damageBoost).level}";
        GetTextMeshPro((int)Texts.AttackSpeedBoostLevelText).text = $"Lv. {upgrade.GetState(attackSpeedBoost).level}";

        int level = upgrade.GetState(selectedData).level;
        UpgradeAvailability availability = upgrade.GetUpgradeAvailability(selectedData);
        bool locked = level == 0;
        bool maxLevel = availability == UpgradeAvailability.MaxLevel;
        bool canUpgrade = availability == UpgradeAvailability.Available;
        GetButton((int)Buttons.PurchaseButton).interactable = locked && canUpgrade;
        GetButton((int)Buttons.UpgradeButton).interactable = !locked && canUpgrade;
        GetTextMeshPro((int)Texts.PurchaseCostText).text = locked
            ? $"<sprite name=\"coins\"> {selectedData.GetLevelCost(1).CurrencyPrice:N0}"
            : "자동 등록";
        GetTextMeshPro((int)Texts.UpgradeCostText).text = locked ? "구매 필요" : maxLevel ? "MAX"
            : $"<sprite name=\"coins\"> {selectedData.GetLevelCost(level + 1).CurrencyPrice:N0}";

        SkillStat current = selectedData.SkillType == SkillType.DamageBoost
            ? upgrade.RuntimeStat.DamageBoost : upgrade.RuntimeStat.AttackSpeedBoost;
        string heading = locked ? "미해금" : $"Lv. {level}" + (maxLevel ? " (MAX)" : "");
        string values;
        if (maxLevel)
        {
            values = $"배율 {current.Multiplier:0.##}배 · 쿨타임 {current.Cooldown:0.##}초";
        }
        else
        {
            SkillStat next = new();
            next.Apply(selectedData, level + 1);
            values = locked
                ? $"구매 시 배율 {next.Multiplier:0.##}배 · 쿨타임 {next.Cooldown:0.##}초"
                : $"배율 {current.Multiplier:0.##}배 → {next.Multiplier:0.##}배 · 쿨타임 {current.Cooldown:0.##}초 → {next.Cooldown:0.##}초";
        }

        GetTextMeshPro((int)Texts.SkillDescriptionText).text =
            $"<b>{selectedData.DisplayName} · {heading}</b>\n{selectedData.Description} (지속 {selectedData.Duration:0.##}초 · 마나 {skills.ManaCost:0})\n{values}";
    }

    private void OnDestroy()
    {
        // 한 번도 열지 않아 Start가 실행되지 않은 화면은 구독한 적이 없다.
        if (!subscribed)
            return;

        upgrade.UnsubscribeUpgradeChanged(Refresh);
        stock.UnsubscribeStockDataChange(Refresh);
    }

    protected override IEnumerator OnShow()
    {
        // TODO: 하위 패널별 PanelAnimator.Show를 호출하고 등장 순서와 완료 대기를 조율한다.
        yield break;
    }

    protected override IEnumerator OnHide()
    {
        // TODO: 하위 패널별 PanelAnimator.Hide를 호출하고 퇴장 순서와 완료 대기를 조율한다.
        yield break;
    }
}
