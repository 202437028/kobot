using Unity.Behavior;
using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(BehaviorGraphAgent), typeof(Battery))]
public class RobotUnit : MonoBehaviour
{
    BehaviorGraphAgent agent;
    RobotFormation formation;
    Battery battery;
    EnemyHealth targetHealth;
    [SerializeField] RobotType type = RobotType.Land;
    public RobotType Type => type;

    public RobotMode Mode { get; private set; }

    void Awake()
    {
        agent = GetComponent<BehaviorGraphAgent>();
        battery = GetComponent<Battery>();
        formation = FindAnyObjectByType<RobotFormation>(); // 仮：グレーボックス用
    }

    void OnEnable()
    {
        battery.Depleted += OnDepleted;
        battery.Recharged += OnRecharged;
    }

    void OnDisable()
    {
        battery.Depleted -= OnDepleted;
        battery.Recharged -= OnRecharged;
        StopWatchingTarget();
    }

    void Start()
    {
        agent.SetVariableValue("Leader", formation.gameObject);
        SetMode(battery.IsEmpty ? RobotMode.Sleep : RobotMode.Follow); // 電池切れで生まれたらスリープから
    }

    void OnDepleted() => SetMode(RobotMode.Sleep);
    void OnRecharged() => SetMode(RobotMode.Follow);

    public void SetMode(RobotMode mode)
    {
        // スリープ中は、スリープ以外の命令を受け付けない
        if (battery.IsEmpty && mode != RobotMode.Sleep) return;

        Mode = mode;
        agent.SetVariableValue("Mode", mode);

        if (mode == RobotMode.Follow) formation.Join(gameObject);
        else formation.Leave(gameObject);
    }

    public void AttackTarget(GameObject target)
    {
        if (battery.IsEmpty) return;

        EnemyHealth health = target.GetComponent<EnemyHealth>();
        if (health == null || health.IsDead) return;

        StopWatchingTarget();
        targetHealth = health;
        targetHealth.Died += OnTargetDied;

        agent.SetVariableValue("Target", target); // Modeより先に書く（BTの再起動時に読まれるため）
        SetMode(RobotMode.Attack);
    }

    void OnTargetDied()
    {
        StopWatchingTarget();
        SetMode(RobotMode.Follow); // 倒したら隊列に戻る
    }

    void StopWatchingTarget()
    {
        if (targetHealth != null) targetHealth.Died -= OnTargetDied;
        targetHealth = null;
    }
}