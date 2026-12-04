using System;
using System.Collections.Generic;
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

    readonly Collider[] hits = new Collider[32];
    readonly HashSet<IHittable> alreadyHit = new();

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

        HitEverythingInRange();
        return Status.Success;
    }

    protected override void OnEnd() => telegraph?.Hide(); // 中断されたときも円を消す

    void HitEverythingInRange()
    {
        alreadyHit.Clear(); // 1体に複数のColliderがあっても、1回だけ当てる
        int mask = LayerMask.GetMask("Robot", "Player");
        int count = Physics.OverlapSphereNonAlloc(Self.Value.transform.position, Radius, hits, mask);

        for (int i = 0; i < count; i++)
        {
            IHittable target = hits[i].GetComponentInParent<IHittable>();
            if (target != null && alreadyHit.Add(target)) target.TakeHit();
        }
    }
}