using System;
using UnityEngine;

public class Battery : MonoBehaviour, IHittable
{
    [SerializeField] float max = 100f;
    [SerializeField] float drainPerSec = 20f; // テスト用に速め（5秒で空）。本番で調整

    ChargeArea chargeArea;

    public float CurrentPower { get; private set; }
    public float Ratio => CurrentPower / max;
    public bool IsEmpty => CurrentPower <= 0f;

    public event Action Depleted;  // 電力が0になった瞬間
    public event Action Recharged; // 0から回復した瞬間
    public void Deplete() => CurrentPower = 0f; // パージ直後の「電池切れで出現」に使う
        [SerializeField, Range(0f, 1f)] float hitDamageRatio = 0.4f; // 被弾1回で、最大電力の何割を失うか

    public event Action Hit; // ひるみ演出などに使う

    public void TakeHit()
    {
        if (IsEmpty) return;

        CurrentPower = Mathf.Max(0f, CurrentPower - max * hitDamageRatio);
        Hit?.Invoke();
        if (IsEmpty) Depleted?.Invoke();
    }

    [ContextMenu("Test Hit")]
    void TestHit() => TakeHit(); // 確認用：Inspectorから被弾させる

    void Awake()
    {
        chargeArea = FindAnyObjectByType<ChargeArea>(); // 仮：グレーボックス用
        CurrentPower = max;
    }

    void Update()
    {
        bool wasEmpty = IsEmpty;

        if (chargeArea.Contains(transform.position))
            CurrentPower = max; // 範囲内は瞬時に全回復
        else
            CurrentPower = Mathf.Max(0f, CurrentPower - drainPerSec * Time.deltaTime);

        if (!wasEmpty && IsEmpty) Depleted?.Invoke();
        if (wasEmpty && !IsEmpty) Recharged?.Invoke();
    }
}