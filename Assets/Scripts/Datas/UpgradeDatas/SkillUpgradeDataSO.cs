using UnityEngine;

[CreateAssetMenu(menuName = "Game/Upgrade/Skill")]
public sealed class SkillUpgradeDataSO : UpgradeDataSO
{
    [SerializeField] private SkillType skillType;
    [SerializeField, TextArea(2, 4)] private string description;
    [SerializeField, Min(1f)] private float baseMultiplier = 1.1f;
    [SerializeField, Min(0f)] private float multiplierPerLevel = 0.1f;
    [SerializeField, Min(0f)] private float baseCooldown = 30f;
    [SerializeField, Min(0f)] private float cooldownReductionPerLevel = 0.5f;
    [SerializeField, Min(0f)] private float minimumCooldown = 10f;
    [SerializeField, Min(0f)] private float duration = 10f;

    public SkillType SkillType => skillType;
    public string Description => description;
    public float BaseMultiplier => baseMultiplier;
    public float MultiplierPerLevel => multiplierPerLevel;
    public float BaseCooldown => baseCooldown;
    public float CooldownReductionPerLevel => cooldownReductionPerLevel;
    public float MinimumCooldown => minimumCooldown;
    public float Duration => duration;
}
