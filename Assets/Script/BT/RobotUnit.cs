using Unity.Behavior;
using UnityEngine;

[RequireComponent(typeof(BehaviorGraphAgent))]
public class RobotUnit : MonoBehaviour
{
    BehaviorGraphAgent agent;
    RobotFormation formation;

    public RobotMode Mode { get; private set; }

    void Awake()
    {
        agent = GetComponent<BehaviorGraphAgent>();
        formation = FindAnyObjectByType<RobotFormation>(); // ！！仮置きのグレーボックス用です！！
    }

    void Start() => SetMode(RobotMode.Follow);

    public void SetMode(RobotMode mode)
    {
        Mode = mode;
        agent.SetVariableValue("Mode", mode);

        if (mode == RobotMode.Follow) formation.Join(gameObject);
        else formation.Leave(gameObject);
    }
}