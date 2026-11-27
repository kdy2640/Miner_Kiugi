using System;
using UnityEngine;

public interface IReadableStockData
{
    int Currency { get; }
    int Diamond { get; }
}

[Serializable]
public class StockData : IReadableStockData
{
    [Min(0)] public int currency;
    [Min(0)] public int diamond;

    public int Currency => currency;
    public int Diamond => diamond;
}
