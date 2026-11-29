using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class DrillWeaponModule : WeaponModule
{
    public override WeaponStat Stat => GameManager.Instance.Upgrade.RuntimeStat.Drill;

    public override void Resolve(GameObject targetBlock, Vector3 playerPosition, Vector3 attackDirection)
    {
        DrillStat stat = (DrillStat)Stat;
        BlockActor firstBlock = targetBlock.GetComponent<BlockActor>();
        Vector3 origin = targetBlock.transform.position;
        HashSet<BlockActor> hitBlocks = new() { firstBlock };
        firstBlock.TakeDamage(stat.AttackDamage);

        if (stat.PenetrationCount == 0)
            return;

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

            block.TakeDamage(stat.AttackDamage);
            penetrationCount++;
            if (penetrationCount >= stat.PenetrationCount)
                break;
        }
    }
}
