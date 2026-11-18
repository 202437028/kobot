using Unity.Behavior;
using UnityEngine;

[RequireComponent(typeof(BehaviorGraphAgent), typeof(Battery))]
public class RobotUnit : MonoBehaviour
{
    BehaviorGraphAgent agent;
    RobotFormation formation;
    Battery battery;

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
    }

    void Start()
    {
        agent.SetVariableValue("Leader", formation.gameObject);
        SetMode(RobotMode.Follow);
    }

    void OnDepleted() => SetMode(RobotMode.Sleep);
    void OnRecharged() => SetMode(RobotMode.Follow);

    public void SetMode(RobotMode mode)
    {
        if (battery.IsEmpty && mode != RobotMode.Sleep) return;

        Mode = mode;
        agent.SetVariableValue("Mode", mode);

        if (mode == RobotMode.Follow) formation.Join(gameObject);
        else formation.Leave(gameObject);
    }
}