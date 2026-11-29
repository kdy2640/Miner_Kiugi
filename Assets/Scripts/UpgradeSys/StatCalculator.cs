using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class StatCalculator
{
    public RuntimeStat Calculate(IReadOnlyList<UpgradeState> upgradeStates)
    {
        RuntimeStat calculatedStat = new();

        foreach (UpgradeState state in upgradeStates)
        {
            if (state.level <= 0)
                continue;

            switch (state.data)
            {
                case SkillUpgradeDataSO skillData:
                {
                    SkillStat skillStat = skillData.SkillType switch
                    {
                        SkillType.DamageBoost => calculatedStat.DamageBoost,
                        SkillType.AttackSpeedBoost => calculatedStat.AttackSpeedBoost,
                        _ => throw new ArgumentOutOfRangeException(nameof(skillData.SkillType))
                    };

                    skillStat.Apply(skillData, state.level);
                    break;
                }
                case WeaponUpgradeDataSO weaponData:
                {
                    WeaponStat weaponStat = weaponData.WeaponType switch
                    {
                        WeaponType.Drill => calculatedStat.Drill,
                        WeaponType.Lightning => calculatedStat.Lightning,
                        WeaponType.Missile => calculatedStat.Missile,
                        _ => throw new ArgumentOutOfRangeException(nameof(weaponData.WeaponType))
                    };

                    StatModifier[] modifiers = new StatModifier[weaponData.StatModifiers.Count];
                    for (int i = 0; i < modifiers.Length; i++)
                    {
                        WeaponStatModifier modifier = weaponData.StatModifiers[i];
                        modifiers[i] = new StatModifier
                        {
                            statType = modifier.StatType,
                            modifierType = modifier.modifierType,
                            value = modifier.value
                        };
                    }

                    weaponStat.Apply(modifiers, state.level);
                    break;
                }
                case DrillUpgradeDataSO drillData:
                    calculatedStat.Drill.Apply(drillData.StatModifiers, state.level);
                    break;
                case LightningUpgradeDataSO lightningData:
                    calculatedStat.Lightning.Apply(lightningData.StatModifiers, state.level);
                    break;
                case MissileUpgradeDataSO missileData:
                    calculatedStat.Missile.Apply(missileData.StatModifiers, state.level);
                    break;
                default:
                    throw new InvalidOperationException("지원하지 않는 업그레이드 데이터입니다.");
            }
        }

        return calculatedStat;
    }

    internal static float ApplyModifier(float current, StatModifier modifier, int level)
    {
        float amount = modifier.value * level;
        return modifier.modifierType switch
        {
            ModifierType.Add => current + amount,
            ModifierType.Multiply => current * (1f + amount),
            ModifierType.Max => Mathf.Max(current, amount),
            _ => throw new ArgumentOutOfRangeException(nameof(modifier.modifierType))
        };
    }
}
