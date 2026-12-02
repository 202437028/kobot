using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wander", story: "[Self] wanders", category: "Action", id: "ef201b7726d229644a8bb525ffca95dc")]
public partial class WanderAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    const float Radius = 4f;      // 出現地点からこの範囲をうろつく
    const float Speed = 1.5f;     // ゆっくり歩く（回り込む隙を作るため）
    const float TurnSpeed = 120f; // 度/秒。振り向きを遅くして、死角を狙いやすく
    const float MinWait = 1f;
    const float MaxWait = 2.5f;

    Vector3 home;
    Vector3 destination;
    float waitUntil;
    bool initialized;

    protected override Status OnStart()
    {
        if (!initialized)
        {
            home = Self.Value.transform.position; // 最初の位置を「家」として覚える
            initialized = true;
        }
        PickDestination();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Time.time < waitUntil) return Status.Running; // 立ち止まり中

        Transform self = Self.Value.transform;
        Vector3 toDest = destination - self.position;
        toDest.y = 0f;

        if (toDest.magnitude < 0.1f)
        {
            waitUntil = Time.time + UnityEngine.Random.Range(MinWait, MaxWait);
            PickDestination();
            return Status.Running;
        }

        // まず目的地の方を向き、向きがほぼ合ってから歩く
        Quaternion look = Quaternion.LookRotation(toDest);
        self.rotation = Quaternion.RotateTowards(self.rotation, look, TurnSpeed * Time.deltaTime);
        if (Quaternion.Angle(self.rotation, look) < 15f)
            self.position += toDest.normalized * Mathf.Min(Speed * Time.deltaTime, toDest.magnitude);

        return Status.Running;
    }

    protected override void OnEnd()
    {
    }

    void PickDestination()
    {
        Vector2 offset = UnityEngine.Random.insideUnitCircle * Radius;
        destination = new Vector3(home.x + offset.x, home.y, home.z + offset.y);
    }
}
