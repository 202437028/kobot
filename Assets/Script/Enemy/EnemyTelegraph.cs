using UnityEngine;

public class EnemyTelegraph : MonoBehaviour
{
    [SerializeField] Transform ring; // 子に置いた平たいCylinder（赤）

    void Awake() => ring.gameObject.SetActive(false);

    // progress：0（予兆の開始）→ 1（攻撃の瞬間）で、円が最大の大きさまで広がる
    public void Show(float radius, float progress)
    {
        if (!ring.gameObject.activeSelf) ring.gameObject.SetActive(true);

        float diameter = radius * 2f * Mathf.Clamp01(progress);
        Vector3 parentScale = transform.lossyScale; // 敵のScale(2,2,2)の影響を打ち消す
        ring.localScale = new Vector3(diameter / parentScale.x, ring.localScale.y, diameter / parentScale.z);
    }

    public void Hide() => ring.gameObject.SetActive(false);
}