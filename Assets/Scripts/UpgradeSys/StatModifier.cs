using System;

public enum StatType
{
    AttackDamage = 0,
    AttackSpeed = 1,
    AttackRange = 2,
    PenetrationCount = 3,
    BranchCount = 4,
    ExplosionRadius = 5
}

public enum ModifierType
{
    Add,
    Multiply,
    Max
}

[Serializable]
public struct StatModifier
{
    public StatType statType;
    public ModifierType modifierType;
    public float value;
}
