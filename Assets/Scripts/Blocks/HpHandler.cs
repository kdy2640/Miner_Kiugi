using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class HpHandler : MonoBehaviour
{
    private Action onDied;

    public float MaxHp { get; private set; }
    public float CurrentHp { get; private set; }

    public void Init(float maxHp)
    {
        MaxHp = maxHp;
        CurrentHp = maxHp;
    }

    public void TakeDamage(float damage)
    {
        if (damage <= 0f || CurrentHp <= 0f)
            return;

        CurrentHp = Mathf.Max(CurrentHp - damage, 0f);
        if (CurrentHp == 0f)
            onDied?.Invoke();
    }

    public void SubscribeDying(Action callback)
    {
        onDied += callback;
    }

    public void UnSubscribeDying(Action callback)
    {
        onDied -= callback;
    }
}
