using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Upgrade/Weapon")]
public sealed class WeaponUpgradeDataSO : UpgradeDataSO
{
    [SerializeField] private WeaponType weaponType;
    [SerializeReference] private List<WeaponStatModifier> statModifiers = new();

    public WeaponType WeaponType => weaponType;
    public IReadOnlyList<WeaponStatModifier> StatModifiers => statModifiers;

    private void OnValidate()
    {
        for (int i = 0; i < statModifiers.Count; i++)
        {
            switch (weaponType)
            {
                case WeaponType.Drill:
                    if (statModifiers[i] is not DrillStatModifier)
                        statModifiers[i] = new DrillStatModifier();
                    break;
                case WeaponType.Lightning:
                    if (statModifiers[i] is not LightningStatModifier)
                        statModifiers[i] = new LightningStatModifier();
                    break;
                case WeaponType.Missile:
                    if (statModifiers[i] is not MissileStatModifier)
                        statModifiers[i] = new MissileStatModifier();
                    break;
            }
        }
    }
}
