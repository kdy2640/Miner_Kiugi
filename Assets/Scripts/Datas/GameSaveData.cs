using System;
using System.Collections.Generic;

[Serializable]
public class GameSaveData
{
    public PlayerSaveData player = new();
    public StockSaveData stock = new();
    public List<UpgradeSaveData> upgrades = new();
}

[Serializable]
public class PlayerSaveData
{
    public int lastStage = 1;
    public int rebirthCount;
    public long earnedCurrency;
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
