using System;
using UnityEngine;

public enum LightningStatType
{
    AttackDamage = 0,
    AttackSpeed = 1,
    AttackRange = 2,
    BranchCount = 4
}

[Serializable]
public sealed class LightningStat : WeaponStat
{
    [SerializeField] private int branchCount = 1;

    public override WeaponType WeaponType => WeaponType.Lightning;
    public int BranchCount => branchCount;

    protected override void ApplyModifier(StatModifier modifier, int level)
    {
        switch (modifier.statType)
        {
            case StatType.BranchCount:
                if (modifier.modifierType != ModifierType.Add || modifier.value != (int)modifier.value)
                    throw new ArgumentException("분기 횟수에는 정수 가산 보정만 적용할 수 있습니다.", nameof(modifier));
                branchCount += (int)modifier.value * level;
                break;
            default:
                base.ApplyModifier(modifier, level);
                break;
        }
    }
}
