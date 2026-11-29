using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UI_Main : UI_Base
{
    private enum Buttons { DamageBoostButton, AttackSpeedBoostButton, GameplayClickArea, RewardChestButton }
    private enum Texts { DamageBoostStatusText, AttackSpeedBoostStatusText, CurrentManaText, ClickBoostMultiplierText, CurrencyBoostTimeText }
    private enum Images { ClickBoostDurationLine }
    private enum GameObjects { CurrencyBoostIndicator }

    private SkillResolver skills;
    private Vector2 chestVelocity;

    protected override void OnInit()
    {
        Bind<Button>(typeof(Buttons));
        Bind<TextMeshProUGUI>(typeof(Texts));
        Bind<Image>(typeof(Images));
        Bind<GameObject>(typeof(GameObjects));
        GetButton((int)Buttons.DamageBoostButton).onClick.AddListener(
            () => skills.TryResolve(SkillType.DamageBoost));
        GetButton((int)Buttons.AttackSpeedBoostButton).onClick.AddListener(
            () => skills.TryResolve(SkillType.AttackSpeedBoost));
        GetButton((int)Buttons.GameplayClickArea).onClick.AddListener(OnClickGameplay);
        GetButton((int)Buttons.RewardChestButton).onClick.AddListener(OnClickRewardChest);
    }

    private void Start()
    {
        skills = FindFirstObjectByType<SkillResolver>();
        Refresh();
    }

    private void Update()
    {
        Refresh(Time.deltaTime);
    }

    private void OnClickGameplay()
    {
        skills.RegisterClickBoost();
        Refresh();
    }

    private void OnClickRewardChest()
    {
        if (skills.TryOpenChest())
            GameManager.Instance.Utility.Audio.PlaySFX(SFXType.Global_Confirm);
        Refresh();
    }

    private void Refresh(float deltaTime = 0f)
    {
        GetTextMeshPro((int)Texts.CurrentManaText).text = $"{Mathf.FloorToInt(skills.CurrentMana)}/{skills.MaxMana:0}";
        UpdateRewardChest(deltaTime);
        float currencyBoostRemaining = skills.CurrencyBoostRemaining;
        GetGameObject((int)GameObjects.CurrencyBoostIndicator).SetActive(currencyBoostRemaining > 0f);
        int seconds = Mathf.CeilToInt(currencyBoostRemaining);
        GetTextMeshPro((int)Texts.CurrencyBoostTimeText).text = $"돈 x3\n{seconds / 60:00}:{seconds % 60:00}";
        float remainingRatio = skills.ClickBoostRemainingRatio;
        TextMeshProUGUI multiplierText = GetTextMeshPro((int)Texts.ClickBoostMultiplierText);
        multiplierText.gameObject.SetActive(remainingRatio > 0f);
        multiplierText.text = $"x{skills.ClickBoostMultiplier:0.00}";
        Image durationLine = GetImage((int)Images.ClickBoostDurationLine);
        durationLine.gameObject.SetActive(remainingRatio > 0f);
        durationLine.rectTransform.anchorMax = new Vector2(remainingRatio, 1f);
        for (int i = 0; i < 2; i++)
        {
            SkillType type = (SkillType)i;
            bool unlocked = skills.IsUnlocked(type);
            bool active = skills.IsActive(type);
            float cooldown = skills.GetRemainingCooldown(type);
            Button button = GetButton(i);
            bool enoughMana = skills.CurrentMana >= skills.ManaCost;
            button.interactable = unlocked && !active && cooldown <= 0f && enoughMana;
            ColorBlock colors = button.colors;
            colors.disabledColor = active
                ? new Color32(73, 138, 177, 255)
                : new Color32(63, 76, 88, 255);
            button.colors = colors;
            GetTextMeshPro(i).text = !unlocked ? "미해금"
                : active ? $"사용 중\n{Mathf.CeilToInt(skills.GetRemainingDuration(type))}초"
                : cooldown > 0f ? $"대기\n{Mathf.CeilToInt(cooldown)}초"
                : !enoughMana ? "마나 부족"
                : "사용 가능";
        }
    }

    private void UpdateRewardChest(float deltaTime)
    {
        RectTransform chest = (RectTransform)GetButton((int)Buttons.RewardChestButton).transform;
        if (!skills.HasRewardChest)
        {
            chest.gameObject.SetActive(false);
            return;
        }

        Bounds area = RectTransformUtility.CalculateRelativeRectTransformBounds(
            transform, GetButton((int)Buttons.GameplayClickArea).transform);
        const float padding = 20f;
        Vector2 min = new Vector2(
            area.min.x + chest.rect.width * chest.pivot.x + padding,
            area.min.y + chest.rect.height * chest.pivot.y + padding);
        Vector2 max = new Vector2(
            area.max.x - chest.rect.width * (1f - chest.pivot.x) - padding,
            area.max.y - chest.rect.height * (1f - chest.pivot.y) - padding);
        Vector3 position = chest.localPosition;

        if (!chest.gameObject.activeSelf)
        {
            position.x = Random.Range(min.x, max.x);
            position.y = Random.Range(min.y, max.y);
            float angle = Random.Range(0f, Mathf.PI * 2f);
            chestVelocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 45f;
        }
        else
        {
            position.x += chestVelocity.x * deltaTime;
            position.y += chestVelocity.y * deltaTime;
            if (position.x < min.x || position.x > max.x)
            {
                position.x = Mathf.Clamp(position.x, min.x, max.x);
                chestVelocity.x = -chestVelocity.x;
            }
            if (position.y < min.y || position.y > max.y)
            {
                position.y = Mathf.Clamp(position.y, min.y, max.y);
                chestVelocity.y = -chestVelocity.y;
            }
        }

        chest.localPosition = position;
        chest.gameObject.SetActive(true);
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
