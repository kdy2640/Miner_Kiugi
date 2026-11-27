using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Upgrade/Drill")]
public sealed class DrillUpgradeDataSO : UpgradeDataSO
{
    [SerializeField] private List<StatModifier> statModifiers = new();

    public IReadOnlyList<StatModifier> StatModifiers => statModifiers;
}
