using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Approach", story: "[Self] approaches [Target]", category: "Action", id: "22aa43a31d467bbcce0cb2d74be0cce9")]
public partial class ApproachTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    const float Speed = 2.5f;       // 徘徊(1.5)より速く、プレイヤー(5)より遅い
    const float TurnSpeed = 180f;
    const float GiveUpTime = 4f;    // 追いつけなければ諦めて、狙いを選び直す

    const float ReachBeyondBody = 1.2f; // 体の表面からこの距離に入ったら攻撃に移る

    float giveUpAt;
    float attackRange;

    protected override Status OnStart()
    {
        if (Target.Value == null) return Status.Failure;

        Vector3 ext = Self.Value.GetComponent<Collider>().bounds.extents;
        attackRange = Mathf.Max(ext.x, ext.z) + ReachBeyondBody; // 通常の敵：1 + 1.2 = 2.2
        giveUpAt = Time.time + GiveUpTime;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        // 狙っていた相手が消えた・眠った・時間切れ → 失敗して選び直し
        if (Target.Value == null || Time.time > giveUpAt) return Status.Failure;
        RobotUnit robot = Target.Value.GetComponent<RobotUnit>();
        if (robot != null && robot.Mode == RobotMode.Sleep) return Status.Failure;

        Transform self = Self.Value.transform;
        Vector3 toTarget = Target.Value.transform.position - self.position;
        toTarget.y = 0f;

        // 相手の方を向く（向きが攻撃の予兆にもなる）
        if (toTarget.sqrMagnitude > 0.01f)
        {
            Quaternion look = Quaternion.LookRotation(toTarget);
            self.rotation = Quaternion.RotateTowards(self.rotation, look, TurnSpeed * Time.deltaTime);
        }

        float dist = toTarget.magnitude;
        if (dist <= attackRange) return Status.Success;

        self.position += toTarget / dist * Mathf.Min(Speed * Time.deltaTime, dist - attackRange);
        return Status.Running;
    }
}