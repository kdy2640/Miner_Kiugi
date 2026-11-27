using System;
using System.Collections.Generic;
using UnityEngine;

public static class UpgradeDataLoader
{
    private static Dictionary<string, UpgradeDataSO> upgradeDataMap;

    public static UpgradeDataSO GetData(string id)
    {
        if (TryGetData(id, out UpgradeDataSO data))
            return data;

        Debug.LogWarning($"UpgradeDataSO를 찾을 수 없습니다. id: {id}");
        return null;
    }

    public static bool TryGetData(string id, out UpgradeDataSO data)
    {
        Initialize();
        return upgradeDataMap.TryGetValue(id, out data);
    }

    private static void Initialize()
    {
        if (upgradeDataMap != null)
            return;

        Dictionary<string, UpgradeDataSO> dataMap = new();
        foreach (UpgradeDataSO data in Resources.LoadAll<UpgradeDataSO>("SOs/UpgradeDatas"))
        {
            if (string.IsNullOrEmpty(data.Id))
                throw new InvalidOperationException($"UpgradeDataSO의 ID가 비어 있습니다: {data.name}");

            if (!dataMap.TryAdd(data.Id, data))
                throw new InvalidOperationException($"UpgradeDataSO의 ID가 중복됩니다: {data.Id}");
        }

        upgradeDataMap = dataMap;
    }
}
