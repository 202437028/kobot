using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Area Attack", story: "[Self] attacks around", category: "Action", id: "299c3abc71624467d82cdc11362199a0")]
public partial class AreaAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    const float ReachBeyondBody = 1.5f;
    const float TelegraphTime = 0.8f;

    EnemyTelegraph telegraph;
    float radius;
    float startTime;

    protected override Status OnStart()
    {
        telegraph = Self.Value.GetComponent<EnemyTelegraph>();
        if (telegraph == null) return Status.Failure;

        Vector3 ext = Self.Value.GetComponent<Collider>().bounds.extents;
        radius = Mathf.Max(ext.x, ext.z) + ReachBeyondBody; // 通常の敵：1 + 1.5 = 2.5
        startTime = Time.time;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        float progress = (Time.time - startTime) / TelegraphTime;
        telegraph.Show(radius, progress);
        if (progress < 1f) return Status.Running; // 予兆中

        AreaHit.HitAround(Self.Value.transform.position, radius);
        return Status.Success;
    }

    protected override void OnEnd() => telegraph?.Hide(); // 中断されたときも円を消す
}