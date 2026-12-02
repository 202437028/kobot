using UnityEngine;

public class TargetReticle : MonoBehaviour
{
    [SerializeField] TargetSelector selector;
    [SerializeField] Transform marker;
    [SerializeField] float spinSpeed = 90f; // 度/秒。回して目立たせる

    void LateUpdate()
    {
        EnemyHealth target = selector.Current;
        bool hasTarget = target != null;

        if (marker.gameObject.activeSelf != hasTarget)
            marker.gameObject.SetActive(hasTarget);
        if (!hasTarget) return;

        Vector3 pos = target.transform.position;
        marker.position = new Vector3(pos.x, 0.05f, pos.z); // 敵の足元
        // 敵の当たり判定より一回り大きくして、体に隠れないようにする
        Bounds bounds = target.GetComponent<Collider>().bounds;
        float diameter = Mathf.Max(bounds.size.x, bounds.size.z) * 1.4f;
        marker.localScale = new Vector3(diameter, marker.localScale.y, diameter);
        marker.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }
}