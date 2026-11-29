using System;
using UnityEngine;

public enum DrillStatType
{
    AttackDamage = 0,
    AttackSpeed = 1,
    AttackRange = 2,
    PenetrationCount = 3
}

[Serializable]
public sealed class DrillStat : WeaponStat
{
    [SerializeField, Tooltip("최초 타격 이후 추가로 관통할 수 있는 대상 수")]
    private int penetrationCount = 0;

    public override WeaponType WeaponType => WeaponType.Drill;
    public int PenetrationCount => penetrationCount;

    protected override void ApplyModifier(StatModifier modifier, int level)
    {
        switch (modifier.statType)
        {
            case StatType.PenetrationCount:
                if (modifier.modifierType != ModifierType.Add || modifier.value != (int)modifier.value)
                    throw new ArgumentException("관통 횟수에는 정수 가산 보정만 적용할 수 있습니다.", nameof(modifier));
                penetrationCount += (int)modifier.value * level;
                break;
            default:
                base.ApplyModifier(modifier, level);
                break;
        }
    }
}
