using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float maxHp = 100f;

    public float CurrentHp { get; private set; }
    public float Ratio => CurrentHp / maxHp;
    public float MaxHp => maxHp;
    public bool IsDead => CurrentHp <= 0f;

    public event Action Died;
    public event Action Damaged;

    void Awake() => CurrentHp = maxHp;

    public void TakeDamage(float amount)
    {
        if (IsDead) return;

        CurrentHp = Mathf.Max(0f, CurrentHp - amount);
        Damaged?.Invoke();
        if (IsDead) Died?.Invoke();
    }
}