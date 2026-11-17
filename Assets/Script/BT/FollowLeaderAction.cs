using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Follow Leader", story: "[Self] follows [Leader]", category: "Action", id: "4f68dc3ccbf33971e69348012dc61721")]
public partial class FollowLeaderAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Leader;

    const float Speed = 4.5f;
    const float SlowRadius = 1.0f;       // 集合点からこの距離に入ると減速し始める
    const float SeparationRadius = 0.8f; // これより近い仲間から離れようとする
    const float SeparationWeight = 1.5f; // 分離の力の強さ

    RobotFormation formation;

    protected override Status OnStart()
    {
        if (Leader.Value == null) return Status.Failure;

        formation = Leader.Value.GetComponent<RobotFormation>();
        if (formation == null) return Status.Failure;

        formation.Join(Self.Value); // 仮：後でMetaAIの担当に移す
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Transform self = Self.Value.transform;
        Vector3 pos = self.position;

        // 集合の力：集合点へ向かう。近いほど弱くなる
        Vector3 toRally = formation.RallyPoint - pos;
        toRally.y = 0f;
        float dist = toRally.magnitude;
        Vector3 seek = dist > 0.01f
            ? toRally / dist * Mathf.Clamp01(dist / SlowRadius)
            : Vector3.zero;

        // 分離の力：近い仲間ほど強く押し返す
        Vector3 separation = Vector3.zero;
        foreach (GameObject other in formation.Members)
        {
            if (other == Self.Value) continue;
            Vector3 away = pos - other.transform.position;
            away.y = 0f;
            float d = away.magnitude;
            if (d > 0.001f && d < SeparationRadius)
                separation += away / d * (1f - d / SeparationRadius);
        }

        Vector3 velocity = seek + separation * SeparationWeight;
        if (velocity.sqrMagnitude > 1f) velocity.Normalize();
        velocity *= Speed;

        self.position += velocity * Time.deltaTime;
        if (velocity.sqrMagnitude > 0.01f)
            self.rotation = Quaternion.LookRotation(velocity);

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}