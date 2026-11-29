using System;
using UnityEngine;

public enum MissileStatType
{
    AttackDamage = 0,
    AttackSpeed = 1,
    AttackRange = 2,
    ExplosionRadius = 5
}

[Serializable]
public sealed class MissileStat : WeaponStat
{
    [SerializeField] private float explosionRadius = 1f;

    public override WeaponType WeaponType => WeaponType.Missile;
    public float ExplosionRadius => explosionRadius;

    protected override void ApplyModifier(StatModifier modifier, int level)
    {
        switch (modifier.statType)
        {
            case StatType.ExplosionRadius:
                explosionRadius = StatCalculator.ApplyModifier(explosionRadius, modifier, level);
                break;
            default:
                base.ApplyModifier(modifier, level);
                break;
        }
    }
}
