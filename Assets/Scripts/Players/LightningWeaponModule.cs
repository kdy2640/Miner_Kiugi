using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class LightningWeaponModule : WeaponModule
{
    [SerializeField] private float branchAngle = 45f;

    public override WeaponStat Stat => GameManager.Instance.Upgrade.RuntimeStat.Lightning;

    public override IEnumerator Resolve(GameObject targetBlock, Vector3 playerPosition,
        Vector3 attackDirection, WeaponAttackPresenter presenter, float damage)
    {
        LightningStat stat = (LightningStat)Stat;
        BlockActor firstBlock = targetBlock.GetComponent<BlockActor>();
        HashSet<BlockActor> hitBlocks = new() { firstBlock };
        List<(BlockActor block, int version)> targets = new() { (firstBlock, firstBlock.SpawnVersion) };
        List<(Vector3 start, Vector3 end)> segments = new()
        {
            (playerPosition, firstBlock.transform.position)
        };

        Queue<(BlockActor source, Vector3 direction, int remainingBranches)> branches = new();
        branches.Enqueue((firstBlock, attackDirection, stat.BranchCount));

        while (branches.Count > 0)
        {
            var branch = branches.Dequeue();
            if (branch.remainingBranches == 0)
                continue;

            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 direction = Quaternion.AngleAxis(branchAngle * side, Vector3.forward) * branch.direction;
                BlockActor currentBlock = branch.source;
                Vector3 position = currentBlock.transform.position;
                int steps = 0;

                // 분기 방향으로 한 번 타격하고, 같은 방향으로 한 번 더 전진한 뒤 다시 분기한다.
                for (; steps < 2; steps++)
                {
                    RaycastHit[] hits = Physics.RaycastAll(
                        position, direction, Mathf.Infinity, Physics.AllLayers, QueryTriggerInteraction.Collide);
                    BlockActor nextBlock = null;
                    float nearestDistance = float.PositiveInfinity;

                    foreach (RaycastHit hit in hits)
                    {
                        if (!hit.collider.CompareTag("Block"))
                            continue;

                        BlockActor block = hit.collider.GetComponent<BlockActor>();
                        if (block == currentBlock || block.CurrentHp <= 0f)
                            continue;

                        if (hit.distance < nearestDistance)
                        {
                            nearestDistance = hit.distance;
                            nextBlock = block;
                        }
                    }

                    if (nextBlock == null)
                        break;

                    Vector3 nextPosition = nextBlock.transform.position;
                    segments.Add((position, nextPosition));
                    position = nextPosition;
                    currentBlock = nextBlock;
                    if (hitBlocks.Add(nextBlock))
                        targets.Add((nextBlock, nextBlock.SpawnVersion));
                }

                if (steps == 2)
                    branches.Enqueue((currentBlock, direction, branch.remainingBranches - 1));
            }
        }

        yield return presenter.PlayLightning(segments);

        foreach (var target in targets)
        {
            BlockActor block = target.block;
            if (block != null && block.gameObject.activeInHierarchy
                && block.SpawnVersion == target.version && block.CurrentHp > 0f)
                block.TakeDamage(damage);
        }
    }
}
