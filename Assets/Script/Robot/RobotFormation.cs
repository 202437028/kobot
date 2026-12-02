using System.Collections.Generic;
using UnityEngine;

public class RobotFormation : MonoBehaviour
{
    [SerializeField] float followDistance = 1.5f;

    readonly List<GameObject> members = new();

    public IReadOnlyList<GameObject> Members => members;

    // プレイヤーの後方にある、ロボットが集まる点
    public Vector3 RallyPoint
    {
        get { return transform.position - transform.forward * followDistance; }
    }

    public void Join(GameObject member)
    {
        if (!members.Contains(member)) members.Add(member);
    }

    public void Leave(GameObject member) => members.Remove(member);
}