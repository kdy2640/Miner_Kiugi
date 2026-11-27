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
