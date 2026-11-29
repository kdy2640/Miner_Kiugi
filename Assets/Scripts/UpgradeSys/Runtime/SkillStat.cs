using System;
using UnityEngine;

[Serializable]
public sealed class SkillStat
{
    [SerializeField] private float multiplier = 1f;
    [SerializeField] private float cooldown;
    [SerializeField] private float duration;

    public float Multiplier => multiplier;
    public float Cooldown => cooldown;
    public float Duration => duration;

    internal void Apply(SkillUpgradeDataSO data, int level)
    {
        multiplier = data.BaseMultiplier + data.MultiplierPerLevel * (level - 1);
        cooldown = Mathf.Max(data.MinimumCooldown,
            data.BaseCooldown - data.CooldownReductionPerLevel * (level - 1));
        duration = data.Duration;
    }
}
