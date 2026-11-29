using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(HpHandler))]
[RequireComponent(typeof(BlockPresenter))]
public sealed class BlockActor : Poolable
{
    [SerializeField] private HpHandler hpHandler;
    [SerializeField] private BlockPresenter presenter;

    private bool isDying;
    private SkillResolver skills;

    public float CurrentHp => hpHandler.CurrentHp;
    public int SpawnVersion { get; private set; }

    private void Awake()
    {
        skills = FindFirstObjectByType<SkillResolver>();
    }

    public override void Initialize(PoolArgs args)
    {
        BlockArgs blockArgs = (BlockArgs)args;
        transform.position = blockArgs.WorldPosition;
        Init(blockArgs.MaxHp);
    }

    public override void ResetState()
    {
        hpHandler.UnSubscribeDying(OnDied);
        presenter.Init();
    }

    public void Init(float maxHp)
    {
        SpawnVersion++;
        isDying = false;
        hpHandler.UnSubscribeDying(OnDied);
        hpHandler.SubscribeDying(OnDied);
        hpHandler.Init(maxHp);
        presenter.Init();
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0f || !gameObject.activeInHierarchy || isDying)
            return;

        presenter.PlayHit();
        hpHandler.TakeDamage(damage);
    }

    private void OnDied()
    {
        isDying = true;
        int rewardAmount = 100 * skills.CurrencyMultiplier;
        GameManager.Instance.StockManager.AddCurrency(rewardAmount);
        skills.TryDropChest();
        presenter.PlayDeath(rewardAmount, RequestReturn);
    }

    private void OnDestroy()
    {
        hpHandler.UnSubscribeDying(OnDied);
    }
}
