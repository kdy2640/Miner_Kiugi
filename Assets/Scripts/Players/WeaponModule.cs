using System;
using UnityEngine;

[Serializable]
public abstract class WeaponModule
{
    [SerializeField] private UpgradeDataSO generalUpgrade;

    public bool IsEnabled => GameManager.Instance.Upgrade.GetState(generalUpgrade).level >= 1;
    public abstract WeaponStat Stat { get; }
    internal float LastResolveTime { get; set; } = float.NegativeInfinity;

    public abstract void Resolve(GameObject targetBlock, Vector3 playerPosition, Vector3 attackDirection);
}
