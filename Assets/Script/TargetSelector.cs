using UnityEngine;

public class TargetSelector : MonoBehaviour
{
    [SerializeField] float searchRadius = 12f;
    [SerializeField] float fovAngle = 90f; // 正面の扇形の角度（左右45°ずつ）
    [SerializeField] LayerMask enemyLayer;

    readonly Collider[] hits = new Collider[32];

    public EnemyHealth Current { get; private set; }

    void Update() => Current = FindTarget();

    EnemyHealth FindTarget()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, searchRadius, hits, enemyLayer);
        float halfFov = fovAngle * 0.5f;

        EnemyHealth best = null;
        float bestDist = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            EnemyHealth enemy = hits[i].GetComponentInParent<EnemyHealth>();
            if (enemy == null || enemy.IsDead) continue;

            Vector3 toEnemy = enemy.transform.position - transform.position;
            toEnemy.y = 0f;

            // 正面の扇形の外にいる敵は候補にしない
            if (Vector3.Angle(transform.forward, toEnemy) > halfFov) continue;

            float dist = toEnemy.sqrMagnitude;
            if (dist < bestDist)
            {
                bestDist = dist;
                best = enemy;
            }
        }
        return best;
    }
}