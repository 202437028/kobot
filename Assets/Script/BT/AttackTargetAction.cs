using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Attack Target", story: "[Self] attacks [Target]", category: "Action", id: "e3a2c502d0d50cb88136ff9faffcb910")]
public partial class AttackTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    const float Speed = 4.5f;
    const float Reach = 0.4f;        // 敵の表面からこの距離に入ったら張り付く
    const float DamagePerSec = 10f;  // 1体あたり。5体なら100HPを2秒で削る

    EnemyHealth health;
    Collider targetCollider;

    protected override Status OnStart()
    {
        if (Target.Value == null) return Status.Failure;

        health = Target.Value.GetComponent<EnemyHealth>();
        targetCollider = Target.Value.GetComponent<Collider>();
        if (health == null || targetCollider == null) return Status.Failure;

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (health.IsDead) return Status.Success;

        Transform self = Self.Value.transform;

        // 敵の中心ではなく「表面の最寄り点」を目指す（大きい敵でも体にめり込まない）
        Vector3 toSurface = targetCollider.ClosestPoint(self.position) - self.position;
        toSurface.y = 0f;
        float dist = toSurface.magnitude;

        if (dist > Reach)
        {
            Vector3 dir = toSurface / dist;
            self.position += dir * Mathf.Min(Speed * Time.deltaTime, dist - Reach);
            self.rotation = Quaternion.LookRotation(dir);
        }
        else
        {
            health.TakeDamage(DamagePerSec * Time.deltaTime);
        }
        return Status.Running;
    }

    protected override void OnEnd()
    {
    }
}