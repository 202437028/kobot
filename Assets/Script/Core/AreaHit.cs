using System.Collections.Generic;
using UnityEngine;

public static class AreaHit
{
    static readonly Collider[] hits = new Collider[32];
    static readonly HashSet<IHittable> alreadyHit = new();

    // 指定範囲のロボットとプレイヤーに1回ずつ当てる
    public static void HitAround(Vector3 center, float radius)
    {
        alreadyHit.Clear();
        int mask = LayerMask.GetMask("Robot", "Player");
        int count = Physics.OverlapSphereNonAlloc(center, radius, hits, mask);

        for (int i = 0; i < count; i++)
        {
            IHittable target = hits[i].GetComponentInParent<IHittable>();
            if (target != null && alreadyHit.Add(target)) target.TakeHit();
        }
    }
}