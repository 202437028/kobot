using System.Collections.Generic;
using UnityEngine;

public class MetaAI : MonoBehaviour
{
    [SerializeField] RobotFormation formation;

    readonly List<RobotUnit> candidates = new();

    // 派遣可能数 = 隊列にいる、その種類のロボットの数
    public int CountAvailable(RobotType type)
    {
        int count = 0;
        foreach (GameObject member in formation.Members)
        {
            if (member.TryGetComponent(out RobotUnit robot) && robot.Type == type) count++;
        }
        return count;
    }

    public void Dispatch(GameObject target)
    {
        EnemyProfile profile = target.GetComponent<EnemyProfile>();
        if (profile == null) return;

        DispatchType(target, RobotType.Land, profile.Stats.Required(RobotType.Land));
        DispatchType(target, RobotType.Air, profile.Stats.Required(RobotType.Air));
    }

    void DispatchType(GameObject target, RobotType type, int required)
    {
        if (required <= 0) return;

        // 先に候補を別リストへ写す（AttackTargetで隊列の名簿が書き換わるため、名簿を直接回さない）
        candidates.Clear();
        foreach (GameObject member in formation.Members)
        {
            if (member.TryGetComponent(out RobotUnit robot) && robot.Type == type)
                candidates.Add(robot);
        }

        // 派遣ルール：敵に近い順に選ぶ（早く着くため）
        Vector3 targetPos = target.transform.position;
        candidates.Sort((a, b) =>
            (a.transform.position - targetPos).sqrMagnitude
            .CompareTo((b.transform.position - targetPos).sqrMagnitude));

        // 派遣数 = 必要数と派遣可能数の小さい方（足りなければ、ある分だけ）
        int count = Mathf.Min(required, candidates.Count);
        for (int i = 0; i < count; i++)
            candidates[i].AttackTarget(target);
    }
}