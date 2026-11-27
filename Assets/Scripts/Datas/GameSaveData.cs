using System;

[Serializable]
public class GameSaveData
{
    public StockSaveData stock = new();
}

[Serializable]
public class StockSaveData
{
    public int currency;
    public int diamond;
}
