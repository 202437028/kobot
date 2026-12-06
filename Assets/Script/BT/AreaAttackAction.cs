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

    const float Radius = 2.5f;
    const float TelegraphTime = 0.8f; // 予兆の長さ：この間に引くか押し切るかを判断する

    EnemyTelegraph telegraph;
    float startTime;

    protected override Status OnStart()
    {
        telegraph = Self.Value.GetComponent<EnemyTelegraph>();
        if (telegraph == null) return Status.Failure;

        startTime = Time.time;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        float progress = (Time.time - startTime) / TelegraphTime;
        telegraph.Show(Radius, progress);
        if (progress < 1f) return Status.Running; // 予兆中

        AreaHit.HitAround(Self.Value.transform.position, Radius);
        return Status.Success;
    }

    protected override void OnEnd() => telegraph?.Hide(); // 中断されたときも円を消す
}