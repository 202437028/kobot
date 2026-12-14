using System.Collections;
using UnityEngine;

// 自分の目で敵を見つけたら、少し遅れて近くの仲間にも警戒を伝える
[RequireComponent(typeof(EnemyUnit))]
public class EnemyAlertRelay : MonoBehaviour
{
    [SerializeField] float radius = 10f;
    [SerializeField] float delay = 0.4f; // 仲間が「振り向いて気づく」までの間

    readonly Collider[] hits = new Collider[16];
    EnemyUnit unit;
    int enemyMask;

    void Awake()
    {
        unit = GetComponent<EnemyUnit>();
        enemyMask = LayerMask.GetMask("Enemy");
    }

    void OnEnable() => unit.Alerted += OnAlerted;
    void OnDisable() => unit.Alerted -= OnAlerted;

    void OnAlerted()
    {
        if (unit.AlertedByAlly) return; // 伝言で気づいた敵は、さらに伝えない（連鎖を防ぐ）
        StartCoroutine(Relay());
    }

    IEnumerator Relay()
    {
        yield return new WaitForSeconds(delay);

        int count = Physics.OverlapSphereNonAlloc(transform.position, radius, hits, enemyMask);
        for (int i = 0; i < count; i++)
        {
            EnemyUnit other = hits[i].GetComponentInParent<EnemyUnit>();
            if (other != null && other != unit) other.AlertByAlly();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}