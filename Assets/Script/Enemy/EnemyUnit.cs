using Unity.Behavior;
using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(BehaviorGraphAgent))]
public class EnemyUnit : MonoBehaviour
{
    BehaviorGraphAgent agent;

    public EnemyMode Mode { get; private set; } = EnemyMode.Patrol;
    public bool IsAlerted => Mode == EnemyMode.Combat;
    public bool AlertedByAlly { get; private set; } // 仲間からの伝言で気づいたか

    public event System.Action Alerted; // 発覚した瞬間に1回だけ

    void Awake() => agent = GetComponent<BehaviorGraphAgent>();

    void Start() => agent.SetVariableValue("Mode", Mode);

    public void Alert() => SetAlerted(false);         // 自分で見つけた・攻撃された
    public void AlertByAlly() => SetAlerted(true);    // 仲間から伝えられた

    void SetAlerted(bool byAlly)
    {
        if (IsAlerted) return; // 発覚は一方通行（未発覚に戻らない）

        AlertedByAlly = byAlly;
        Mode = EnemyMode.Combat;
        agent.SetVariableValue("Mode", Mode);
        Alerted?.Invoke();
    }
}