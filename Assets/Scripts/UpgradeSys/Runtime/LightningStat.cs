using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class LightningStat
{
    [SerializeField] private float attackDamage = 1f;
    [SerializeField] private float attackSpeed = 1f;

    public float AttackDamage => attackDamage;
    public float AttackSpeed => attackSpeed;
    public float AttackInterval => 1f / AttackSpeed;

    internal void Apply(IReadOnlyList<StatModifier> modifiers, int level)
    {
        foreach (StatModifier modifier in modifiers)
        {
            switch (modifier.statType)
            {
                case StatType.AttackDamage:
                    attackDamage = StatCalculator.ApplyModifier(attackDamage, modifier, level);
                    break;
                case StatType.AttackSpeed:
                    attackSpeed = StatCalculator.ApplyModifier(attackSpeed, modifier, level);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(modifier.statType));
            }
        }
    }
}
