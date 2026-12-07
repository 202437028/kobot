using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Sweep", story: "[Self] sweeps", category: "Action", id: "ee3d30d40afb633b3585a8f19e1b8e0f")]
public partial class SweepAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    const float ReachBeyondBody = 1.5f; // 体の表面からこの距離まで届く
    const float TelegraphTime = 0.6f;   // 通常攻撃(0.8)より短い。集合で逃がすか押し切るかの判断時間

    EnemySwarmSensor sensor;
    EnemyTelegraph telegraph;
    float radius;
    float startTime;

    protected override Status OnStart()
    {
        sensor = Self.Value.GetComponent<EnemySwarmSensor>();
        telegraph = Self.Value.GetComponent<EnemyTelegraph>();
        if (sensor == null || telegraph == null || !sensor.ShouldSweep) return Status.Failure;

        sensor.MarkSwept(); // 発動した時点でクールダウン開始
        Vector3 ext = Self.Value.GetComponent<Collider>().bounds.extents;
        radius = Mathf.Max(ext.x, ext.z) + ReachBeyondBody;
        startTime = Time.time;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        float progress = (Time.time - startTime) / TelegraphTime;
        telegraph.Show(radius, progress);
        if (progress < 1f) return Status.Running;

        AreaHit.HitAround(Self.Value.transform.position, radius);
        return Status.Success;
    }

    protected override void OnEnd() => telegraph?.Hide();
}