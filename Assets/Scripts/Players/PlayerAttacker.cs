using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(WeaponAttackPresenter))]
public sealed class PlayerAttacker : MonoBehaviour
{
    [SerializeReference] private List<WeaponModule> weaponModules = new();
    private WeaponAttackPresenter presenter;
    private SkillResolver skills;

    public bool IsAttacking { get; private set; }

    private void Awake()
    {
        presenter = GetComponent<WeaponAttackPresenter>();
        skills = FindFirstObjectByType<SkillResolver>();
    }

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
            float interval = stat.AttackInterval / skills.AttackSpeedMultiplier;
            if (currentTime - module.LastResolveTime < interval)
                continue;

            module.LastResolveTime = currentTime;
            float damage = stat.AttackDamage * skills.DamageMultiplier;
            StartCoroutine(module.Resolve(target.gameObject, playerPosition, attackDirection, presenter, damage));
        }
    }

    private void OnDisable()
    {
        CancelAttacks();
    }

    public void CancelAttacks()
    {
        StopAllCoroutines();
        presenter.ClearEffects();
        IsAttacking = false;
    }
}
