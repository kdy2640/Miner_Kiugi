using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class MissileWeaponModule : WeaponModule
{
    public override WeaponStat Stat => GameManager.Instance.Upgrade.RuntimeStat.Missile;

    public override IEnumerator Resolve(GameObject targetBlock, Vector3 playerPosition,
        Vector3 attackDirection, WeaponAttackPresenter presenter, float damage)
    {
        MissileStat stat = (MissileStat)Stat;
        BlockActor firstBlock = targetBlock.GetComponent<BlockActor>();
        Vector3 center = targetBlock.transform.position;
        float radius = stat.ExplosionRadius;
        HashSet<BlockActor> hitBlocks = new() { firstBlock };
        List<(BlockActor block, int version)> targets = new() { (firstBlock, firstBlock.SpawnVersion) };

        Collider[] colliders = Physics.OverlapSphere(
            center, radius, Physics.AllLayers, QueryTriggerInteraction.Collide);
        foreach (Collider candidate in colliders)
        {
            if (!candidate.CompareTag("Block"))
                continue;

            BlockActor block = candidate.GetComponent<BlockActor>();
            if (block.CurrentHp <= 0f || !hitBlocks.Add(block))
                continue;

            targets.Add((block, block.SpawnVersion));
        }

        yield return presenter.PlayExplosion(center, radius);

        foreach (var target in targets)
        {
            BlockActor block = target.block;
            if (block != null && block.gameObject.activeInHierarchy
                && block.SpawnVersion == target.version && block.CurrentHp > 0f)
                block.TakeDamage(damage);
        }
    }
}
