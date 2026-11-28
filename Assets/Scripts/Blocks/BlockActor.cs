using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(HpHandler))]
[RequireComponent(typeof(BlockPresenter))]
public sealed class BlockActor : Poolable
{
    [SerializeField] private HpHandler hpHandler;
    [SerializeField] private BlockPresenter presenter;

    private bool isDying;

    public float CurrentHp => hpHandler.CurrentHp;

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
        presenter.PlayDeath(RequestReturn);
    }

    private void OnDestroy()
    {
        hpHandler.UnSubscribeDying(OnDied);
    }
}
