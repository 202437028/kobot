using UnityEngine;

public class EnemySeparation : MonoBehaviour
{
    [SerializeField] float radius = 2.6f;   // 敵の体(2m)＋少しの余白
    [SerializeField] float strength = 6f;   // 押し返す速さ（m/秒）

    readonly Collider[] neighbors = new Collider[16];
    int enemyMask;

    void Awake() => enemyMask = LayerMask.GetMask("Enemy");

    // BTが動かした「後」に押し返すため、LateUpdateで処理する
    void LateUpdate()
    {
        Vector3 pos = transform.position;
        Vector3 push = Vector3.zero;

        int count = Physics.OverlapSphereNonAlloc(pos, radius, neighbors, enemyMask);
        for (int i = 0; i < count; i++)
        {
            if (neighbors[i].gameObject == gameObject) continue;

            Vector3 away = pos - neighbors[i].transform.position;
            away.y = 0f;
            float d = away.magnitude;
            if (d > 0.001f) push += away / d * (1f - d / radius); // 近いほど強く押す
        }

        transform.position += push * strength * Time.deltaTime;
    }
}