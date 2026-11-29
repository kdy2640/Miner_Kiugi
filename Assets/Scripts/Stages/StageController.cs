using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BlockSpawner))]
public sealed class StageController : MonoBehaviour
{
    [SerializeField] private BlockSpawner spawner;
    [SerializeField] private PlayerActor player;
    [SerializeField] private Transform playerStartPoint;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private StageTransitionPresenter transition;
    [SerializeField, Min(1)] private int baseHP = 10;
    [SerializeField, Min(1)] private int baseCount = 10;
    [SerializeField, Min(1)] private int columnCount = 5;
    [SerializeField] private Vector2 cellSpacing = Vector2.one;

    private int currentStage;
    private int totalBlockCount;
    private float stageEndTime;
    private bool isRunning;
    private bool isTransitioning;
    private int? pendingStage;
    private UI_ProgressionBar[] progressionBars;

    private void Awake()
    {
        spawner.Init(this);
    }

    private IEnumerator Start()
    {
        progressionBars = FindObjectsByType<UI_ProgressionBar>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        yield return new WaitUntil(() => GameManager.Instance.Utility.Save.IsLoaded);
        StartStage(GameManager.Instance.PlayerData.lastStage);
    }

    private void Update()
    {
        RefreshProgressionBar();
    }

    public void StartStage(int stage)
    {
        pendingStage = stage;
        GameManager.Instance.PlayerData.lastStage = stage;
        if (isTransitioning)
            return;

        isTransitioning = true;
        isRunning = false;
        player.SetStageActive(false);
        StartCoroutine(TransitionRoutine());
    }

    private IEnumerator TransitionRoutine()
    {
        while (pendingStage.HasValue)
        {
            yield return transition.Cover();
            int stage = pendingStage.Value;
            pendingStage = null;
            CreateStage(stage);
            yield return transition.Reveal();
        }

        stageEndTime = Time.time + 30f;
        isRunning = true;
        isTransitioning = false;
        player.SetStageActive(true);
        RefreshProgressionBar();
    }

    private void CreateStage(int stage)
    {
        EndStage();
        player.ResetForStage(playerStartPoint.position);
        cameraController.SnapToPlayer();
        currentStage = stage;
        GameManager.Instance.PlayerData.lastStage = stage;

        int hp = Mathf.CeilToInt(baseHP + stage / 5f);
        int count = Mathf.CeilToInt((baseCount + stage) * 1.2f);

        for (int i = 0; i < count; i++)
        {
            int column = i % columnCount;
            int row = i / columnCount;
            Vector3 position = transform.TransformPoint(
                new Vector3(column * cellSpacing.x, -row * cellSpacing.y, 0f));

            spawner.Spawn(position, hp);
        }

        totalBlockCount = count;
    }

    public void OnAllBlocksReturned()
    {
        RefreshProgressionBar();
    }

    private void RefreshProgressionBar()
    {
        if (!isRunning)
            return;

        float remainingTime = Mathf.Max(0f, stageEndTime - Time.time);
        int aliveCount = spawner.GetAliveCount();
        if (remainingTime <= 0f)
        {
            GameManager.Instance.Utility.Audio.PlaySFX(SFXType.Return_Blocked);
            StartStage(currentStage);
            return;
        }
        if (aliveCount == 0)
        {
            GameManager.Instance.Utility.Audio.PlaySFX(SFXType.Player_Land);
            StartStage(currentStage + 1);
            return;
        }

        foreach (UI_ProgressionBar bar in progressionBars)
        {
            if (!bar.isActiveAndEnabled)
                continue;

            bar.SetRemainingTime(Mathf.CeilToInt(remainingTime));
            bar.SetStage(currentStage);
            bar.SetProgress(aliveCount, totalBlockCount);
        }
    }

    public void EndStage()
    {
        isRunning = false;
        spawner.Clear();
    }
}
