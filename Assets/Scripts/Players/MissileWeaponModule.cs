using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class MissileWeaponModule : WeaponModule
{
    public override WeaponStat Stat => GameManager.Instance.Upgrade.RuntimeStat.Missile;

    public override void Resolve(GameObject targetBlock, Vector3 playerPosition, Vector3 attackDirection)
    {
        MissileStat stat = (MissileStat)Stat;
        BlockActor firstBlock = targetBlock.GetComponent<BlockActor>();
        Vector3 center = targetBlock.transform.position;
        HashSet<BlockActor> hitBlocks = new() { firstBlock };
        firstBlock.TakeDamage(stat.AttackDamage);

        Collider[] colliders = Physics.OverlapSphere(
            center, stat.ExplosionRadius, Physics.AllLayers, QueryTriggerInteraction.Collide);
        foreach (Collider candidate in colliders)
        {
            if (!candidate.CompareTag("Block"))
                continue;

            BlockActor block = candidate.GetComponent<BlockActor>();
            if (block.CurrentHp <= 0f || !hitBlocks.Add(block))
                continue;

            block.TakeDamage(stat.AttackDamage);
        }
    }
}
