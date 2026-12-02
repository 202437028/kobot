using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class ChargeArea : MonoBehaviour
{
    [SerializeField] float radius = 3f;
    [SerializeField] int segments = 48;

    public float Radius => radius;

    void Awake() => DrawCircle();

    // ロボットのBatteryが「範囲内か」を問い合わせる窓口
    public bool Contains(Vector3 worldPos)
    {
        Vector3 d = worldPos - transform.position;
        d.y = 0f;
        return d.sqrMagnitude <= radius * radius;
    }

    void DrawCircle()
    {
        var line = GetComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = segments;
        for (int i = 0; i < segments; i++)
        {
            float t = i / (float)segments * Mathf.PI * 2f;
            line.SetPosition(i, new Vector3(Mathf.Cos(t) * radius, 0.05f, Mathf.Sin(t) * radius));
        }
    }
}