using System;
using UnityEngine;

[Serializable]
public sealed class RuntimeStat
{
    [SerializeField] private DrillStat drill = new();
    [SerializeField] private LightningStat lightning = new();
    [SerializeField] private MissileStat missile = new();

    public DrillStat Drill => drill;
    public LightningStat Lightning => lightning;
    public MissileStat Missile => missile;
}
