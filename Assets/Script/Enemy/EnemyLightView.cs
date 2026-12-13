using UnityEngine;

// 敵の状態に合わせて、目と背面の排熱口の光り方を切り替える（表示専用）
[RequireComponent(typeof(EnemyUnit), typeof(EnemyAnimationView))]
public class EnemyLightView : MonoBehaviour
{
    [SerializeField] Renderer eye;                   // 通常時の色はマテリアルのまま
    [SerializeField] Renderer[] vents;
    [SerializeField] Color alertedEyeColor = new Color(1f, 0.12f, 0.1f);

    [Header("硬直中の排熱口（攻め時の合図）")]
    [SerializeField] float blinkPerSec = 4f;
    [SerializeField, Range(0f, 1f)] float blinkDarkness = 0.8f; // 消えるときにどれだけ暗くするか

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    EnemyUnit unit;
    EnemyAnimationView motion;
    MaterialPropertyBlock mpb;
    bool eyeAlerted;
    bool blinking;

    void Awake()
    {
        unit = GetComponent<EnemyUnit>();
        motion = GetComponent<EnemyAnimationView>();
        mpb = new MaterialPropertyBlock();
    }

    void LateUpdate()
    {
        if (unit.IsAlerted != eyeAlerted)
        {
            eyeAlerted = unit.IsAlerted;
            if (eyeAlerted) SetColor(eye, alertedEyeColor);
            else eye.SetPropertyBlock(null);
        }

        if (motion.IsRecovering) Blink();
        else if (blinking) foreach (var vent in vents) vent.SetPropertyBlock(null); // マテリアルの色に戻す
        blinking = motion.IsRecovering;
    }

    void Blink()
    {
        bool dark = Mathf.Repeat(Time.time * blinkPerSec, 1f) > 0.5f;
        foreach (var vent in vents)
        {
            Color color = vent.sharedMaterial.GetColor(BaseColorId);
            SetColor(vent, dark ? Color.Lerp(color, Color.black, blinkDarkness) : color);
        }
    }

    void SetColor(Renderer target, Color color)
    {
        mpb.SetColor(BaseColorId, color);
        target.SetPropertyBlock(mpb);
    }
}
