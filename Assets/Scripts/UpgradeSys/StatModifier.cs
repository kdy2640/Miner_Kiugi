using System;

public enum StatType
{
    AttackDamage,
    AttackSpeed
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
