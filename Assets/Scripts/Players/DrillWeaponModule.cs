using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class DrillWeaponModule : WeaponModule
{
    public override WeaponStat Stat => GameManager.Instance.Upgrade.RuntimeStat.Drill;

    public override IEnumerator Resolve(GameObject targetBlock, Vector3 playerPosition,
        Vector3 attackDirection, WeaponAttackPresenter presenter, float damage)
    {
        DrillStat stat = (DrillStat)Stat;
        BlockActor firstBlock = targetBlock.GetComponent<BlockActor>();
        Vector3 origin = targetBlock.transform.position;
        Vector3 end = origin;
        HashSet<BlockActor> hitBlocks = new() { firstBlock };
        List<(BlockActor block, int version)> targets = new() { (firstBlock, firstBlock.SpawnVersion) };

        if (stat.PenetrationCount > 0)
        {
            RaycastHit[] hits = Physics.RaycastAll(
                origin, attackDirection, Mathf.Infinity, Physics.AllLayers, QueryTriggerInteraction.Collide);
            Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));

            int penetrationCount = 0;
            foreach (RaycastHit hit in hits)
            {
                if (!hit.collider.CompareTag("Block"))
                    continue;

                BlockActor block = hit.collider.GetComponent<BlockActor>();
                if (block.CurrentHp <= 0f || !hitBlocks.Add(block))
                    continue;

                targets.Add((block, block.SpawnVersion));
                end = origin + attackDirection * Vector3.Dot(block.transform.position - origin, attackDirection);
                penetrationCount++;
                if (penetrationCount >= stat.PenetrationCount)
                    break;
            }
        }

        yield return presenter.PlayDrill(playerPosition, end);

        foreach (var target in targets)
        {
            BlockActor block = target.block;
            if (block != null && block.gameObject.activeInHierarchy
                && block.SpawnVersion == target.version && block.CurrentHp > 0f)
                block.TakeDamage(damage);
        }
    }
}
