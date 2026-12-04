using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Select Target", story: "[Self] selects [Target]", category: "Action", id: "24409c36b46ca6510792b7635652d82a")]
public partial class SelectTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    const float SearchRadius = 8f;

    readonly Collider[] hits = new Collider[32];

    protected override Status OnStart()
    {
        Vector3 pos = Self.Value.transform.position;

        // 1. 近くで「起動中」のロボットのうち、最も近い個体を狙う
        GameObject best = null;
        float bestDist = float.MaxValue;
        int count = Physics.OverlapSphereNonAlloc(pos, SearchRadius, hits, LayerMask.GetMask("Robot"));
        for (int i = 0; i < count; i++)
        {
            RobotUnit robot = hits[i].GetComponentInParent<RobotUnit>();
            if (robot == null || robot.Mode == RobotMode.Sleep) continue;

            float d = (robot.transform.position - pos).sqrMagnitude;
            if (d < bestDist)
            {
                bestDist = d;
                best = robot.gameObject;
            }
        }

        // 2. ロボットがいなければプレイヤーを狙う
        if (best == null)
        {
            count = Physics.OverlapSphereNonAlloc(pos, SearchRadius, hits, LayerMask.GetMask("Player"));
            if (count > 0) best = hits[0].gameObject;
        }

        Target.Value = best;
        return best != null ? Status.Success : Status.Failure;
    }
}