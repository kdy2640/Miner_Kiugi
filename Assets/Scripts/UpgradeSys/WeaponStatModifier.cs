using System;

[Serializable]
public abstract class WeaponStatModifier
{
    public ModifierType modifierType;
    public float value;

    public abstract StatType StatType { get; }
}

[Serializable]
public sealed class DrillStatModifier : WeaponStatModifier
{
    public DrillStatType statType;

    public override StatType StatType => (StatType)statType;
}

[Serializable]
public sealed class LightningStatModifier : WeaponStatModifier
{
    public LightningStatType statType;

    public override StatType StatType => (StatType)statType;
}

[Serializable]
public sealed class MissileStatModifier : WeaponStatModifier
{
    public MissileStatType statType;

    public override StatType StatType => (StatType)statType;
}
