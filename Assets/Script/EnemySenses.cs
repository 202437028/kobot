using UnityEngine;

[RequireComponent(typeof(EnemyUnit), typeof(EnemyHealth))]
public class EnemySenses : MonoBehaviour
{
    [SerializeField] float viewRadius = 6f;
    [SerializeField] float viewAngle = 120f; // 正面の扇形。残りの240°が死角
    [SerializeField] LayerMask targetLayers;  // Robot と Player を選ぶ

    readonly Collider[] hits = new Collider[32];
    EnemyUnit unit;
    EnemyHealth health;

    void Awake()
    {
        unit = GetComponent<EnemyUnit>();
        health = GetComponent<EnemyHealth>();
    }

    void OnEnable() => health.Damaged += unit.Alert;   // 攻撃されたら発覚
    void OnDisable() => health.Damaged -= unit.Alert;

    void Update()
    {
        if (unit.IsAlerted) return; // 発覚後は見張る必要がない
        if (SeesAnyone()) unit.Alert();
    }

    bool SeesAnyone()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, viewRadius, hits, targetLayers);
        for (int i = 0; i < count; i++)
        {
            Vector3 toTarget = hits[i].transform.position - transform.position;
            toTarget.y = 0f;
            if (Vector3.Angle(transform.forward, toTarget) <= viewAngle * 0.5f) return true;
        }
        return false;
    }

    // Sceneビューで視界の範囲を確認するための線（再生しなくても表示される）
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 left = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;
        Vector3 right = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward;
        Gizmos.DrawLine(transform.position, transform.position + left * viewRadius);
        Gizmos.DrawLine(transform.position, transform.position + right * viewRadius);
    }
}