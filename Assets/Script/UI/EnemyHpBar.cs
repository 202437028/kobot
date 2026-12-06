using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class EnemyHpBar : MonoBehaviour
{
    [SerializeField] Transform barRoot; // 子の空オブジェクト（頭上に置く）
    [SerializeField] Transform fill;    // barRootの子の赤いQuad

    EnemyHealth health;
    Camera cam;
    float fullWidth;

    void Awake()
    {
        health = GetComponent<EnemyHealth>();
        cam = Camera.main;
        fullWidth = fill.localScale.x;
    }

    void OnEnable() => health.Damaged += Refresh;
    void OnDisable() => health.Damaged -= Refresh;

    void Start() => Refresh();

    void LateUpdate() => barRoot.rotation = cam.transform.rotation; // 常にカメラの方を向く

    void Refresh()
    {
        float width = fullWidth * health.Ratio;
        fill.localScale = new Vector3(width, fill.localScale.y, fill.localScale.z);
        // 左端をそろえたまま、右から減っていくように位置をずらす
        fill.localPosition = new Vector3(-(fullWidth - width) * 0.5f, 0f, -0.01f);
    }
}