using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float max = 100f;

    public float CurrentHp { get; private set; }
    public float Ratio => CurrentHp / max;
    public bool IsDead => CurrentHp <= 0f;
    public event Action Died;
    public event Action Damaged;

    void Awake() => CurrentHp = max;

    public void TakeDamage(float amount)
    {
        if (IsDead) return; // 死亡後の追撃で、Diedが2回呼ばれるのを防ぐ

        CurrentHp = Mathf.Max(0f, CurrentHp - amount);
        if (IsDead) Died?.Invoke();
    }
}