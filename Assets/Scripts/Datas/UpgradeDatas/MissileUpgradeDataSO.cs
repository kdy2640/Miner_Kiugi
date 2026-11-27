using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Upgrade/Missile")]
public sealed class MissileUpgradeDataSO : UpgradeDataSO
{
    [SerializeField] private List<StatModifier> statModifiers = new();

    public IReadOnlyList<StatModifier> StatModifiers => statModifiers;
}
