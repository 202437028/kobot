using UnityEngine;

// プレイヤーの状態（移動・号令・被弾・ゲームオーバー）に合わせて、Visual のモーションを切り替える（表示専用）
// 号令と被弾は上半身のレイヤーに重ねるので、歩きながらでも足は止まらない
[RequireComponent(typeof(CharacterController), typeof(PlayerHealth), typeof(PlayerCommand))]
public class PlayerAnimationView : MonoBehaviour
{
    [SerializeField] Animator animator;              // 未設定なら子から探す
    [SerializeField] float moveThreshold = 0.3f;     // これ以上の速さ(m/s)なら Walk
    [SerializeField] float fadeTime = 0.1f;
    [SerializeField] float actionFadeTime = 0.05f;   // 号令と被弾はすぐ反応させる

    const int BaseLayer = 0, UpperLayer = 1;
    const string Idle = "Idle", Walk = "Walk", Down = "Down",
                 None = "None", Command = "Command", Gather = "Gather", Hit = "Hit";

    CharacterController controller;
    PlayerHealth health;
    PlayerCommand command;

    string current;
    bool acting;          // 上半身のモーションを再生中
    float actingUntil;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        health = GetComponent<PlayerHealth>();
        command = GetComponent<PlayerCommand>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void OnEnable()
    {
        command.Attacked += OnAttacked;
        command.Gathered += OnGathered;
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    void OnDisable()
    {
        command.Attacked -= OnAttacked;
        command.Gathered -= OnGathered;
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
    }

    void OnAttacked() => Act(Command);
    void OnGathered() => Act(Gather);
    void OnDamaged() => Act(Hit);

    void OnDied()
    {
        // ゲームオーバーで Time.timeScale が 0 になっても、倒れるモーションは最後まで再生する
        animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        StopAct();
        Play(Down);
    }

    // PlayerMover が動かした後に読む
    void LateUpdate()
    {
        if (health.IsDead) return;

        if (acting && Time.time >= actingUntil) StopAct();

        Vector3 velocity = controller.velocity;
        velocity.y = 0f;
        Play(velocity.magnitude > moveThreshold ? Walk : Idle);
    }

    void Act(string state)
    {
        if (health.IsDead) return;
        acting = true;
        actingUntil = Time.time + ClipLength(state);
        animator.CrossFadeInFixedTime(state, actionFadeTime, UpperLayer, 0f);
    }

    void StopAct()
    {
        acting = false;
        animator.CrossFadeInFixedTime(None, fadeTime, UpperLayer, 0f);
    }

    void Play(string state)
    {
        if (state == current) return;
        current = state;
        animator.CrossFadeInFixedTime(state, fadeTime, BaseLayer, 0f);
    }

    float ClipLength(string clipName)
    {
        foreach (var clip in animator.runtimeAnimatorController.animationClips)
            if (clip.name == clipName) return clip.length;
        return 0.5f;
    }
}
