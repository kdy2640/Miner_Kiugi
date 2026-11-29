using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerMover : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 3f;
    [SerializeField, Min(0f)] private float searchRadius = 10f;
    [SerializeField, Min(0f)] private float minimumDistance = 0.5f;

    public BlockActor Target { get; private set; }

    public void FindTarget()
    {
        Target = null;
        float nearestDistanceSquared = float.PositiveInfinity;
        Vector2 playerPosition = transform.position;

        Collider[] colliders = Physics.OverlapSphere(
            transform.position, searchRadius, Physics.AllLayers, QueryTriggerInteraction.Collide);

        foreach (Collider candidate in colliders)
        {
            if (!candidate.CompareTag("Block"))
                continue;

            BlockActor block = candidate.GetComponent<BlockActor>();
            if (block.CurrentHp <= 0f)
                continue;

            float distanceSquared = ((Vector2)block.transform.position - playerPosition).sqrMagnitude;
            if (distanceSquared < nearestDistanceSquared)
            {
                nearestDistanceSquared = distanceSquared;
                Target = block;
            }
        }
    }

    public void Tick(bool isAttacking, float deltaTime)
    {
        if (Target == null || !Target.gameObject.activeInHierarchy || Target.CurrentHp <= 0f)
            return;

        Vector3 playerPosition = transform.position;
        Vector3 targetPosition = Target.transform.position;
        targetPosition.z = playerPosition.z;

        float distance = Vector3.Distance(playerPosition, targetPosition);
        if (distance <= minimumDistance)
            return;

        float speed = isAttacking ? moveSpeed * 0.1f : moveSpeed;
        float step = Mathf.Min(speed * deltaTime, distance - minimumDistance);
        transform.position = Vector3.MoveTowards(playerPosition, targetPosition, step);
    }
}
