using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class LightningWeaponModule : WeaponModule
{
    [SerializeField] private float branchAngle = 45f;

    public override WeaponStat Stat => GameManager.Instance.Upgrade.RuntimeStat.Lightning;

    public override void Resolve(GameObject targetBlock, Vector3 playerPosition, Vector3 attackDirection)
    {
        LightningStat stat = (LightningStat)Stat;
        BlockActor firstBlock = targetBlock.GetComponent<BlockActor>();
        HashSet<BlockActor> hitBlocks = new() { firstBlock };
        firstBlock.TakeDamage(stat.AttackDamage);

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

                    position = nextBlock.transform.position;
                    currentBlock = nextBlock;
                    if (hitBlocks.Add(nextBlock))
                        nextBlock.TakeDamage(stat.AttackDamage);
                }

                if (steps == 2)
                    branches.Enqueue((currentBlock, direction, branch.remainingBranches - 1));
            }
        }
    }
}
