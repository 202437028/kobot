using UnityEngine;

public class ChargeArea : MonoBehaviour
{
    [SerializeField] float radius = 3f;
    [SerializeField] Transform ringVisual; // ChargeRing のモデル（半径1mで作ってある）

    public float Radius => radius;

    void Awake() => ApplyRadius();

    // Inspector で半径を変えたら、見た目にもすぐ反映する
    void OnValidate() => ApplyRadius();

    // ロボットのBatteryが「範囲内か」を問い合わせる窓口
    public bool Contains(Vector3 worldPos)
    {
        Vector3 d = worldPos - transform.position;
        d.y = 0f;
        return d.sqrMagnitude <= radius * radius;
    }

    void ApplyRadius()
    {
        if (ringVisual != null) ringVisual.localScale = new Vector3(radius, 1f, radius);
    }
}
