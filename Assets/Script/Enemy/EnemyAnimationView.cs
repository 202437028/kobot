using UnityEngine;

// 敵の状態（発覚・予兆・攻撃・被弾・移動）に合わせて、Visual のモーションを切り替える（表示専用）
[RequireComponent(typeof(EnemyUnit), typeof(EnemyHealth), typeof(EnemyTelegraph))]
[RequireComponent(typeof(EnemySwarmSensor))]
public class EnemyAnimationView : MonoBehaviour
{
    [SerializeField] Animator animator;              // 未設定なら子から探す
    [SerializeField] float moveThreshold = 0.3f;     // これ以上の速さ(m/s)なら Move
    [SerializeField] float fadeTime = 0.1f;
    [SerializeField] float hitInterval = 2f;         // 張り付かれると毎フレーム被弾するので、Hit はこの間隔まで

    const string Idle = "Idle", Move = "Move", Alert = "Alert", Hit = "Hit",
                 AttackWindup = "AttackWindup", AttackSlam = "AttackSlam",
                 SweepWindup = "SweepWindup", SweepSwing = "SweepSwing", Recover = "Recover";

    EnemyUnit unit;
    EnemyHealth health;
    EnemyTelegraph telegraph;
    EnemySwarmSensor sensor;

    string action;        // 再生中の1回きりのモーション。null なら Idle / Move
    float actionUntil;
    string current;
    bool sweeping;
    float sweptAt = float.NegativeInfinity;
    float nextHit;
    Vector3 lastPos;
    float speed;

    public bool IsRecovering => action == Recover; // 攻撃後の硬直中（攻め時）

    bool IsAttacking => action == AttackWindup || action == AttackSlam
                     || action == SweepWindup || action == SweepSwing;

    void Awake()
    {
        unit = GetComponent<EnemyUnit>();
        health = GetComponent<EnemyHealth>();
        telegraph = GetComponent<EnemyTelegraph>();
        sensor = GetComponent<EnemySwarmSensor>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        lastPos = transform.position;
    }

    void OnEnable()
    {
        unit.Alerted += OnAlerted;
        health.Damaged += OnDamaged;
        sensor.Swept += OnSwept;
        telegraph.Started += OnTelegraphStarted;
        telegraph.Finished += OnTelegraphFinished;
    }

    void OnDisable()
    {
        unit.Alerted -= OnAlerted;
        health.Damaged -= OnDamaged;
        sensor.Swept -= OnSwept;
        telegraph.Started -= OnTelegraphStarted;
        telegraph.Finished -= OnTelegraphFinished;
    }

    void OnAlerted()
    {
        if (!IsAttacking) Begin(Alert);
    }

    void OnDamaged()
    {
        if (action != null || Time.time < nextHit) return; // 攻撃や硬直は被弾で止めない
        nextHit = Time.time + hitInterval;
        Begin(Hit);
    }

    void OnSwept() => sweptAt = Time.time;

    void OnTelegraphStarted()
    {
        sweeping = Time.time - sweptAt < 0.2f; // なぎ払いは、発動の直後に予兆が始まる
        Begin(sweeping ? SweepWindup : AttackWindup);
        actionUntil = float.PositiveInfinity;  // 予兆が終わるまで構えたまま待つ
    }

    void OnTelegraphFinished(bool attacked)
    {
        if (attacked) Begin(sweeping ? SweepSwing : AttackSlam, 0f); // 構えの最後と同じ姿勢から始まる
        else action = null;                                          // 予兆の途中で中断された
    }

    // BT と EnemySeparation が動かした後の位置から速さを求める
    void LateUpdate()
    {
        Vector3 delta = transform.position - lastPos;
        delta.y = 0f;
        lastPos = transform.position;
        float raw = Time.deltaTime > 0f ? delta.magnitude / Time.deltaTime : 0f;
        speed = Mathf.Lerp(speed, raw, 0.3f); // 1フレームのガタつきで Move/Idle が点滅しないように
        bool moving = speed > moveThreshold;

        if (action != null && Time.time >= actionUntil)
        {
            if (action == AttackSlam || action == SweepSwing) Begin(Recover, 0f);
            else action = null;
        }
        if (action == Recover && moving) action = null; // BT が先に歩き出したら、硬直の姿勢のまま滑らせない

        if (action == null) Play(moving ? Move : Idle, fadeTime);
    }

    void Begin(string state) => Begin(state, fadeTime);

    void Begin(string state, float fade)
    {
        action = state;
        actionUntil = Time.time + ClipLength(state);
        current = null; // 同じモーションでも最初から再生し直す
        Play(state, fade);
    }

    void Play(string state, float fade)
    {
        if (animator == null || state == current) return;
        current = state;
        if (fade > 0f) animator.CrossFadeInFixedTime(state, fade, 0, 0f);
        else animator.Play(state, 0, 0f);
    }

    float ClipLength(string clipName)
    {
        var ctrl = animator != null ? animator.runtimeAnimatorController : null;
        if (ctrl != null)
            foreach (var clip in ctrl.animationClips)
                if (clip.name == clipName) return clip.length;
        return 0.5f;
    }
}
