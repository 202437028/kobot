using UnityEngine;

public class EnemyTelegraph : MonoBehaviour
{
    [SerializeField] Transform ring; // 子に置いた平たいCylinder（赤）

    float lastProgress;

    public event System.Action Started;        // 予兆が始まった瞬間
    public event System.Action<bool> Finished; // 予兆が終わった瞬間（true：攻撃が出た / false：途中で中断）

    void Awake() => ring.gameObject.SetActive(false);

    // progress：0（予兆の開始）→ 1（攻撃の瞬間）で、円が最大の大きさまで広がる
    public void Show(float radius, float progress)
    {
        bool starting = !ring.gameObject.activeSelf;
        if (starting) ring.gameObject.SetActive(true);
        lastProgress = progress;

        float diameter = radius * 2f * Mathf.Clamp01(progress);
        Vector3 parentScale = transform.lossyScale; // 敵のScale(2,2,2)の影響を打ち消す
        ring.localScale = new Vector3(diameter / parentScale.x, ring.localScale.y, diameter / parentScale.z);

        if (starting) Started?.Invoke();
    }

    public void Hide()
    {
        if (!ring.gameObject.activeSelf) return;

        ring.gameObject.SetActive(false);
        Finished?.Invoke(lastProgress >= 1f);
    }
}