using System;
using System.Collections.Generic;
using UnityEngine;

public enum WeaponType
{
    Drill = 0,
    Lightning = 1,
    Missile = 2
}

[Serializable]
public abstract class WeaponStat
{
    [SerializeField] private float attackDamage = 1f;
    [SerializeField] private float attackSpeed = 1f;
    [SerializeField] private float attackRange = 1f;

    public abstract WeaponType WeaponType { get; }
    public float AttackDamage => attackDamage;
    public float AttackSpeed => attackSpeed;
    public float AttackRange => attackRange;
    public float AttackInterval => 1f / AttackSpeed;

    internal void Apply(IReadOnlyList<StatModifier> modifiers, int level)
    {
        foreach (StatModifier modifier in modifiers)
            ApplyModifier(modifier, level);
    }

    protected virtual void ApplyModifier(StatModifier modifier, int level)
    {
        switch (modifier.statType)
        {
            case StatType.AttackDamage:
                attackDamage = StatCalculator.ApplyModifier(attackDamage, modifier, level);
                break;
            case StatType.AttackSpeed:
                attackSpeed = StatCalculator.ApplyModifier(attackSpeed, modifier, level);
                break;
            case StatType.AttackRange:
                attackRange = StatCalculator.ApplyModifier(attackRange, modifier, level);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(modifier.statType));
        }
    }
}
