using System;
using UnityEngine;

public class Battery : MonoBehaviour
{
    [SerializeField] float max = 100f;
    [SerializeField] float drainPerSec = 20f; // テスト用に速め（5秒で空）。本番で調整

    ChargeArea chargeArea;

    public float Current { get; private set; }
    public float Ratio => Current / max;
    public bool IsEmpty => Current <= 0f;

    public event Action Depleted;  // 電力が0になった瞬間
    public event Action Recharged; // 0から回復した瞬間

    void Awake()
    {
        chargeArea = FindAnyObjectByType<ChargeArea>(); // 仮：グレーボックス用
        Current = max;
    }

    void Update()
    {
        bool wasEmpty = IsEmpty;

        if (chargeArea.Contains(transform.position))
            Current = max; // 範囲内は瞬時に全回復
        else
            Current = Mathf.Max(0f, Current - drainPerSec * Time.deltaTime);

        if (!wasEmpty && IsEmpty) Depleted?.Invoke();
        if (wasEmpty && !IsEmpty) Recharged?.Invoke();
    }
}