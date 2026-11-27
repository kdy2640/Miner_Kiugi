using System;
using System.Collections.Generic;

[Serializable]
public class GameSaveData
{
    public StockSaveData stock = new();
    public List<UpgradeSaveData> upgrades = new();
}

[Serializable]
public class StockSaveData
{
    public int currency;
    public int diamond;
}

[Serializable]
public class UpgradeSaveData
{
    public string id;
    public int level;

    public UpgradeSaveData(string id, int level)
    {
        this.id = id;
        this.level = level;
    }
}
