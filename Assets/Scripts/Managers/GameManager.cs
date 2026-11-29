using UnityEngine;

[DisallowMultipleComponent]
public sealed class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerSaveData PlayerData { get; } = new();
    public StockManager StockManager { get; private set; }
    public UpgradeManager Upgrade { get; private set; }
    public UtilityManager Utility { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        StockManager = GetComponent<StockManager>();
        Upgrade = GetComponent<UpgradeManager>();
        Utility = GetComponentInChildren<UtilityManager>(true);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
