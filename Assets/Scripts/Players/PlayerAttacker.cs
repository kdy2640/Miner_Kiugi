using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerAttacker : MonoBehaviour
{
    [SerializeReference] private List<WeaponModule> weaponModules = new();

    public bool IsAttacking { get; private set; }

    public void Tick(BlockActor target, Vector3 playerPosition, float currentTime)
    {
        IsAttacking = false;
        if (target == null || !target.gameObject.activeInHierarchy || target.CurrentHp <= 0f)
            return;

        Vector3 attackDirection = target.transform.position - playerPosition;
        attackDirection.z = 0f;
        float distanceSquared = attackDirection.sqrMagnitude;
        attackDirection.Normalize();

        foreach (WeaponModule module in weaponModules)
        {
            if (!module.IsEnabled)
                continue;

            WeaponStat stat = module.Stat;
            if (distanceSquared > stat.AttackRange * stat.AttackRange)
                continue;

            IsAttacking = true;
            if (currentTime - module.LastResolveTime < stat.AttackInterval)
                continue;

            module.Resolve(target.gameObject, playerPosition, attackDirection);
            module.LastResolveTime = currentTime;

            if (!target.gameObject.activeInHierarchy || target.CurrentHp <= 0f)
            {
                IsAttacking = false;
                break;
            }
        }
    }
}
