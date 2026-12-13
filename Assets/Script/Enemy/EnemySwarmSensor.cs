using UnityEngine;

[RequireComponent(typeof(EnemyProfile))]
public class EnemySwarmSensor : MonoBehaviour
{
    [SerializeField] float contactMargin = 0.8f; // 体の表面からこの距離までを「張り付き」とみなす
    [SerializeField] float cooldown = 4f;         // なぎ払いの間隔

    readonly Collider[] hits = new Collider[32];
    EnemyProfile profile;
    Collider body;
    int robotMask;
    float readyAt;

    public event System.Action Swept; // なぎ払いが発動した瞬間

    void Awake()
    {
        profile = GetComponent<EnemyProfile>();
        body = GetComponent<Collider>();
        robotMask = LayerMask.GetMask("Robot");
    }

    public int Required =>
        profile.Stats.Required(RobotType.Land) + profile.Stats.Required(RobotType.Air);

    public int AttachedCount
    {
        get
        {
            Vector3 ext = body.bounds.extents;
            float radius = Mathf.Max(ext.x, ext.z) + contactMargin;
            int count = Physics.OverlapSphereNonAlloc(transform.position, radius, hits, robotMask);

            int attached = 0;
            for (int i = 0; i < count; i++)
            {
                RobotUnit robot = hits[i].GetComponentInParent<RobotUnit>();
                if (robot != null && robot.Mode == RobotMode.Attack) attached++;
            }
            return attached;
        }
    }

    // 必要数に達したら（必要数ちょうども含む）なぎ払う
    public bool ShouldSweep => Time.time >= readyAt && Required > 0 && AttachedCount >= Required;

    public void MarkSwept()
    {
        readyAt = Time.time + cooldown;
        Swept?.Invoke();
    }
}