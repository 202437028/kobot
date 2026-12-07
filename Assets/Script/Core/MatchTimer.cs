using System;
using UnityEngine;

public class MatchTimer : MonoBehaviour
{
    [SerializeField] float timeLimit = 180f; // 秒

    public float Remaining { get; private set; }
    public bool IsRunning { get; private set; }

    public event Action TimeUp;

    void Awake() => Remaining = timeLimit;

    void Start() => IsRunning = true;

    void Update()
    {
        if (!IsRunning) return;

        Remaining = Mathf.Max(0f, Remaining - Time.deltaTime);
        if (Remaining > 0f) return;

        IsRunning = false;
        TimeUp?.Invoke();
    }

    public void Stop() => IsRunning = false;
}