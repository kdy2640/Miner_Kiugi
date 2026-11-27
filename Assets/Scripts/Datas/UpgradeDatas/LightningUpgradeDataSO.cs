using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Upgrade/Lightning")]
public sealed class LightningUpgradeDataSO : UpgradeDataSO
{
    [SerializeField] private List<StatModifier> statModifiers = new();

    public IReadOnlyList<StatModifier> StatModifiers => statModifiers;
}
