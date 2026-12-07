using System;
using UnityEngine;

[RequireComponent(typeof(EnemyUnit), typeof(EnemyHealth))]
public class EnemyAmbush : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] float bonusRatio = 0.4f; // 最大HPの何割を削るか

    EnemyUnit unit;
    EnemyHealth health;

    public event Action Ambushed;

    void Awake()
    {
        unit = GetComponent<EnemyUnit>();
        health = GetComponent<EnemyHealth>();
    }

    // 未発覚の状態で当たった最初の1回だけ、大ダメージ
    public void TryAmbush()
    {
        if (unit.IsAlerted) return;

        health.TakeDamage(health.MaxHp * bonusRatio); // ここでDamaged→発覚するので、2回目以降は通らない
        Ambushed?.Invoke();
    }
}