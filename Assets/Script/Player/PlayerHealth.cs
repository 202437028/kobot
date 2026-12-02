using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IHittable
{
    [SerializeField] int maxHearts = 3;
    [SerializeField] float invincibleTime = 1f; // 範囲攻撃の連続ヒットで一瞬で溶けないように

    float invincibleUntil;

    public int Hearts { get; private set; }
    public int MaxHearts => maxHearts;
    public bool IsDead => Hearts <= 0;

    public event Action Damaged;
    public event Action Died;

    void Awake() => Hearts = maxHearts;

    public void TakeHit()
    {
        if (IsDead || Time.time < invincibleUntil) return;

        Hearts--;
        invincibleUntil = Time.time + invincibleTime;
        Damaged?.Invoke();
        if (IsDead) Died?.Invoke();
    }

    [ContextMenu("Test Hit")]
    void TestHit() => TakeHit();
}