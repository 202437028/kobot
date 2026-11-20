using System;
using UnityEngine;

public class Battery : MonoBehaviour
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