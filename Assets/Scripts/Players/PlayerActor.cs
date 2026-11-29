using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerMover), typeof(PlayerAttacker))]
public sealed class PlayerActor : MonoBehaviour
{
    private PlayerMover mover;
    private PlayerAttacker attacker;
    private bool stageActive = true;

    private void Awake()
    {
        mover = GetComponent<PlayerMover>();
        attacker = GetComponent<PlayerAttacker>();
    }

    private void Update()
    {
        if (!stageActive)
            return;

        mover.FindTarget();
        attacker.Tick(mover.Target, transform.position, Time.time);
        mover.Tick(attacker.IsAttacking, Time.deltaTime);
    }

    public void ResetForStage(Vector3 position)
    {
        attacker.CancelAttacks();
        transform.position = position;
    }

    public void SetStageActive(bool active)
    {
        stageActive = active;
        if (!active)
            attacker.CancelAttacks();
    }
}
