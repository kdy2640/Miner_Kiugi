using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    [SerializeField] private string saveFileName = "save.json";

    private bool loadedSuccessfully;

    public bool IsLoaded => loadedSuccessfully;

    private string SavePath => Path.Combine(Application.persistentDataPath, saveFileName);

    private void Start()
    {
        LoadGame();
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }

    public bool SaveGame()
    {
        // 읽기에 실패한 기존 재고를 기본값으로 덮어쓰지 않는다.
        if (!loadedSuccessfully) return false;

        GameSaveData saveData = CreateSaveData();
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(saveData, true));
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SavePath));
            using (var file = new FileStream(SavePath + ".tmp", FileMode.Create, FileAccess.Write, FileShare.None))
            {
                file.Write(bytes, 0, bytes.Length);
                file.Flush(true);
            }

            if (File.Exists(SavePath)) File.Replace(SavePath + ".tmp", SavePath, SavePath + ".bak");
            else File.Move(SavePath + ".tmp", SavePath);
            return true;
        }
        catch (System.Exception error) when (error is IOException || error is System.UnauthorizedAccessException)
        {
            Debug.LogError($"게임 저장 실패: {SavePath}\n{error.Message}");
            return false;
        }
    }

    public void LoadGame()
    {
        loadedSuccessfully = false;
        if (!HasSave())
        {
            ResetSave();
            return;
        }

        foreach (string path in new[] { SavePath, SavePath + ".bak" })
        {
            if (!File.Exists(path)) continue;
            GameSaveData saveData;
            try
            {
                string json = File.ReadAllText(path);
                saveData = JsonUtility.FromJson<GameSaveData>(json);
                if (saveData == null || saveData.stock == null) throw new InvalidDataException("게임 저장 데이터 형식 오류");
                if (path != SavePath)
                {
                    File.Copy(path, SavePath + ".tmp", true);
                    if (File.Exists(SavePath)) File.Replace(SavePath + ".tmp", SavePath, null);
                    else File.Move(SavePath + ".tmp", SavePath);
                }
            }
            catch (System.Exception error) when (error is IOException || error is InvalidDataException || error is System.UnauthorizedAccessException || error is System.ArgumentException)
            {
                Debug.LogWarning($"게임 저장 읽기 실패: {path}\n{error.Message}");
                continue;
            }

            ApplySaveData(saveData);
            loadedSuccessfully = true;
            return;
        }

        Debug.LogError("게임 저장과 백업을 읽지 못했습니다. 기존 파일을 보존하고 저장을 중단합니다.");
    }

    public void DeleteSave()
    {
        foreach (string path in new[] { SavePath, SavePath + ".bak", SavePath + ".tmp" })
            if (File.Exists(path)) File.Delete(path);
    }

    [ContextMenu("세이브 초기화")]
    public void ResetSave()
    {
        GameManager.Instance.PlayerData.lastStage = 1;
        GameManager.Instance.PlayerData.rebirthCount = 0;
        GameManager.Instance.PlayerData.earnedCurrency = 0;
        GameManager.Instance.Upgrade.ResetUpgradeSaveData();
        GameManager.Instance.StockManager.ResetStockSaveData();
        DeleteSave();
        loadedSuccessfully = true;
    }

    public bool ResetForRebirth()
    {
        PlayerSaveData player = GameManager.Instance.PlayerData;
        if (player.lastStage < 3)
            return false;

        int reward = (int)System.Math.Min(player.earnedCurrency / 1000, int.MaxValue);
        player.lastStage = 1;
        player.rebirthCount++;
        player.earnedCurrency = 0;
        GameManager.Instance.Upgrade.ResetForRebirth();
        StockManager stock = GameManager.Instance.StockManager;
        stock.TryConsumeCurrency(stock.StockData.Currency);
        stock.AddDiamond(reward);
        return true;
    }

    public bool HasSave()
    {
        return File.Exists(SavePath) || File.Exists(SavePath + ".bak");
    }

    private GameSaveData CreateSaveData()
    {
        return new GameSaveData
        {
            player = new PlayerSaveData
            {
                lastStage = GameManager.Instance.PlayerData.lastStage,
                rebirthCount = GameManager.Instance.PlayerData.rebirthCount,
                earnedCurrency = GameManager.Instance.PlayerData.earnedCurrency
            },
            stock = GameManager.Instance.StockManager.CreateStockSaveData(),
            upgrades = GameManager.Instance.Upgrade.CreateUpgradeSaveData()
        };
    }

    private void ApplySaveData(GameSaveData saveData)
    {
        // player 항목이 없는 기존 저장 파일은 첫 스테이지부터 시작한다.
        PlayerSaveData player = saveData.player ?? new PlayerSaveData();
        GameManager.Instance.PlayerData.lastStage = Mathf.Max(1, player.lastStage);
        GameManager.Instance.PlayerData.rebirthCount = player.rebirthCount;
        GameManager.Instance.PlayerData.earnedCurrency = player.earnedCurrency;
        GameManager.Instance.Upgrade.LoadUpgradeSaveData(saveData.upgrades);
        GameManager.Instance.StockManager.LoadStockSaveData(saveData.stock);
    }
}
