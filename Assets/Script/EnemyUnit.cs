using Unity.Behavior;
using UnityEngine;
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(BehaviorGraphAgent))]
public class EnemyUnit : MonoBehaviour
{
    BehaviorGraphAgent agent;

    public EnemyMode Mode { get; private set; } = EnemyMode.Patrol;
    public bool IsAlerted => Mode == EnemyMode.Combat;

    public event System.Action Alerted; // 発覚した瞬間に1回だけ

    void Awake() => agent = GetComponent<BehaviorGraphAgent>();

    void Start() => agent.SetVariableValue("Mode", Mode);

    public void Alert()
    {
        if (IsAlerted) return; // 発覚は一方通行（未発覚に戻らない）

        Mode = EnemyMode.Combat;
        agent.SetVariableValue("Mode", Mode);
        Alerted?.Invoke();
    }
}