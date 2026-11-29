using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class SkillResolver : MonoBehaviour
{
    private const float ClickBoostDuration = 3f;

    [SerializeField] private SkillUpgradeDataSO damageBoost;
    [SerializeField] private SkillUpgradeDataSO attackSpeedBoost;
    [SerializeField, Min(1f)] private float maxMana = 400f;
    [SerializeField, Min(0f)] private float manaRecoveryPerMinute = 100f;
    [SerializeField, Min(0f)] private float manaCost = 50f;
    [SerializeField, Range(0f, 1f)] private float chestDropChance = 0.03f;

    private float currentMana;
    private int clickBoostCount;
    private float clickBoostEndTime;
    private bool hasRewardChest;
    private float currencyBoostEndTime;
    private SkillUpgradeDataSO[] data;
    private readonly float[] effectEndTimes = new float[2];
    private readonly float[] cooldownEndTimes = new float[2];
    private readonly float[] multipliers = { 1f, 1f };
    private UpgradeManager upgrade;
    private bool subscribed;
    private Action onChanged;

    public float DamageMultiplier => IsActive(SkillType.DamageBoost) ? multipliers[0] : 1f;
    public float AttackSpeedMultiplier =>
        (IsActive(SkillType.AttackSpeedBoost) ? multipliers[1] : 1f) * ClickBoostMultiplier;
    public float ClickBoostMultiplier => Time.time < clickBoostEndTime ? 1f + clickBoostCount * 0.02f : 1f;
    public float ClickBoostRemainingRatio => Mathf.Clamp01((clickBoostEndTime - Time.time) / ClickBoostDuration);
    public float CurrentMana => currentMana;
    public float MaxMana => maxMana;
    public float ManaCost => manaCost;
    public bool HasRewardChest => hasRewardChest;
    public float CurrencyBoostRemaining => Mathf.Max(0f, currencyBoostEndTime - Time.time);
    public int CurrencyMultiplier => CurrencyBoostRemaining > 0f ? 3 : 1;

    private void Awake()
    {
        data = new[] { damageBoost, attackSpeedBoost };
        currentMana = maxMana;
    }

    private void Start()
    {
        upgrade = GameManager.Instance.Upgrade;
        upgrade.SubscribeUpgradeChanged(OnUpgradeChanged);
        subscribed = true;
    }

    public bool IsUnlocked(SkillType type)
    {
        return GameManager.Instance.Upgrade.GetState(data[(int)type]).level > 0;
    }

    public bool IsActive(SkillType type)
    {
        return GetRemainingDuration(type) > 0f && IsUnlocked(type);
    }

    public float GetRemainingDuration(SkillType type)
    {
        return Mathf.Max(0f, effectEndTimes[(int)type] - Time.time);
    }

    public float GetRemainingCooldown(SkillType type)
    {
        return Mathf.Max(0f, cooldownEndTimes[(int)type] - Time.time);
    }

    public bool TryResolve(SkillType type)
    {
        if (!IsUnlocked(type) || IsActive(type) || GetRemainingCooldown(type) > 0f || currentMana < manaCost)
            return false;

        currentMana -= manaCost;
        RuntimeStat stats = GameManager.Instance.Upgrade.RuntimeStat;
        SkillStat skill = type == SkillType.DamageBoost ? stats.DamageBoost : stats.AttackSpeedBoost;
        int index = (int)type;
        multipliers[index] = skill.Multiplier;
        effectEndTimes[index] = Time.time + skill.Duration;
        cooldownEndTimes[index] = Time.time + skill.Cooldown;
        onChanged?.Invoke();
        return true;
    }

    public void RegisterClickBoost()
    {
        if (Time.time >= clickBoostEndTime)
            clickBoostCount = 0;

        clickBoostCount = Mathf.Min(clickBoostCount + 1, 25); // 클릭 배율은 최대 1.5배.
        clickBoostEndTime = Time.time + ClickBoostDuration;
        onChanged?.Invoke();
    }

    public bool TryDropChest()
    {
        if (hasRewardChest || CurrencyBoostRemaining > 0f || UnityEngine.Random.value >= chestDropChance)
            return false;

        hasRewardChest = true;
        onChanged?.Invoke();
        return true;
    }

    public bool TryOpenChest()
    {
        if (!hasRewardChest)
            return false;

        hasRewardChest = false;
        currencyBoostEndTime = Time.time + 60f;
        onChanged?.Invoke();
        return true;
    }

    private void Update()
    {
        currentMana = Mathf.Min(maxMana, currentMana + manaRecoveryPerMinute * Time.deltaTime / 60f);
        bool changed = false;
        if (currencyBoostEndTime > 0f && Time.time >= currencyBoostEndTime)
        {
            currencyBoostEndTime = 0f;
            changed = true;
        }
        if (clickBoostCount > 0 && Time.time >= clickBoostEndTime)
        {
            clickBoostCount = 0;
            clickBoostEndTime = 0f;
            changed = true;
        }
        for (int i = 0; i < effectEndTimes.Length; i++)
        {
            if (effectEndTimes[i] > 0f && Time.time >= effectEndTimes[i])
            {
                effectEndTimes[i] = 0f;
                multipliers[i] = 1f;
                changed = true;
            }
            if (cooldownEndTimes[i] > 0f && Time.time >= cooldownEndTimes[i])
            {
                cooldownEndTimes[i] = 0f;
                changed = true;
            }
        }

        if (changed)
            onChanged?.Invoke();
    }

    private void OnUpgradeChanged()
    {
        for (int i = 0; i < data.Length; i++)
        {
            if (IsUnlocked((SkillType)i))
                continue;

            effectEndTimes[i] = 0f;
            cooldownEndTimes[i] = 0f;
            multipliers[i] = 1f;
        }
        onChanged?.Invoke();
    }

    public void SubscribeChanged(Action callback)
    {
        onChanged += callback;
    }

    public void UnsubscribeChanged(Action callback)
    {
        onChanged -= callback;
    }

    private void OnDestroy()
    {
        if (subscribed)
            upgrade.UnsubscribeUpgradeChanged(OnUpgradeChanged);
    }
}
