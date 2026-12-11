using UnityEngine;

// ロボットの状態（BTのMode・移動速度・被弾）に合わせて、Visual のモーションと液晶の表示を切り替える
[RequireComponent(typeof(RobotUnit), typeof(Battery))]
public class RobotStateView : MonoBehaviour
{
    [SerializeField] Animator animator;              // 未設定なら子から探す
    [SerializeField] float moveThreshold = 0.3f;     // これ以上の速さ(m/s)なら Move
    [SerializeField] float fadeTime = 0.1f;

    [Header("液晶")]
    [SerializeField] Renderer screen;                // 未設定なら子の "Screen" を探す
    [SerializeField] Color normalColor = new Color(0.3725f, 0.8902f, 1f);
    [SerializeField] Color attackColor = new Color(1f, 0.2f, 0.2f);
    [SerializeField] float noiseFps = 20f;           // 砂嵐の更新頻度

    const string Idle = "Idle", Move = "Move", Attack = "Attack",
                 Hit = "Hit", Sleep = "Sleep", WakeUp = "WakeUp";

    RobotUnit unit;
    Battery battery;
    Vector3 lastPos;
    float speed;
    float hitUntil, wakeUntil;
    bool wasSleeping;
    string current;

    enum ScreenLook { None, Normal, Attack, Noise }
    ScreenLook screenLook;
    MaterialPropertyBlock mpb;
    Texture2D noiseTex;
    Color32[] noisePixels;
    float nextNoise;
    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");

    void Awake()
    {
        unit = GetComponent<RobotUnit>();
        battery = GetComponent<Battery>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        lastPos = transform.position;

        if (screen == null)
            foreach (var r in GetComponentsInChildren<Renderer>())
                if (r.name == "Screen") { screen = r; break; }
        mpb = new MaterialPropertyBlock();
    }

    void OnDestroy() { if (noiseTex != null) Destroy(noiseTex); }

    void OnEnable() => battery.Hit += OnHit;
    void OnDisable() => battery.Hit -= OnHit;

    void OnHit() => hitUntil = Time.time + ClipLength(Hit);

    // RobotUnit(100) が Mode を書き換えた後に読む
    void LateUpdate()
    {
        Vector3 delta = transform.position - lastPos;
        delta.y = 0f;
        lastPos = transform.position;
        float raw = Time.deltaTime > 0f ? delta.magnitude / Time.deltaTime : 0f;
        speed = Mathf.Lerp(speed, raw, 0.3f); // 1フレームのガタつきで Move/Idle が点滅しないように

        bool sleeping = unit.Mode == RobotMode.Sleep;
        if (wasSleeping && !sleeping) wakeUntil = Time.time + ClipLength(WakeUp);
        wasSleeping = sleeping;

        if (animator != null) Play(Choose(sleeping));
        UpdateScreen(sleeping);
    }

    void UpdateScreen(bool sleeping)
    {
        if (screen == null) return;

        ScreenLook look = sleeping ? ScreenLook.Noise
                        : unit.Mode == RobotMode.Attack ? ScreenLook.Attack
                        : ScreenLook.Normal;

        if (look == ScreenLook.Noise)
        {
            if (look != screenLook || Time.time >= nextNoise)
            {
                RefreshNoise();
                nextNoise = Time.time + 1f / noiseFps;
                screen.GetPropertyBlock(mpb);
                mpb.SetColor(BaseColorId, Color.white);
                mpb.SetTexture(BaseMapId, noiseTex);
                screen.SetPropertyBlock(mpb);
            }
        }
        else if (look != screenLook)
        {
            screen.SetPropertyBlock(null); // テクスチャを外してから色だけ上書き
            screen.GetPropertyBlock(mpb);
            mpb.SetColor(BaseColorId, look == ScreenLook.Attack ? attackColor : normalColor);
            screen.SetPropertyBlock(mpb);
        }
        screenLook = look;
    }

    void RefreshNoise()
    {
        const int W = 32, H = 24;
        if (noiseTex == null)
        {
            noiseTex = new Texture2D(W, H, TextureFormat.RGBA32, false)
                { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            noisePixels = new Color32[W * H];
        }
        for (int i = 0; i < noisePixels.Length; i++)
        {
            byte v = (byte)Random.Range(40, 256);
            noisePixels[i] = new Color32(v, v, v, 255);
        }
        noiseTex.SetPixels32(noisePixels);
        noiseTex.Apply(false);
    }

    string Choose(bool sleeping)
    {
        if (sleeping) return Sleep;
        if (Time.time < wakeUntil) return WakeUp;
        if (Time.time < hitUntil) return Hit;
        if (speed > moveThreshold) return Move;
        if (unit.Mode == RobotMode.Attack) return Attack; // 敵に張り付いて止まっている間
        return Idle;
    }

    void Play(string state)
    {
        if (state == current) return;
        current = state;
        animator.CrossFadeInFixedTime(state, fadeTime, 0, 0f);
    }

    float ClipLength(string clipName)
    {
        var ctrl = animator != null ? animator.runtimeAnimatorController : null;
        if (ctrl != null)
            foreach (var clip in ctrl.animationClips)
                if (clip.name == clipName || clip.name.EndsWith("|" + clipName)) return clip.length;
        return 0.5f;
    }
}
