using UnityEngine;

// 被弾でバイザーを赤く点滅させ、ゲームオーバーでバイザーとコイルを消灯する（表示専用）
[RequireComponent(typeof(PlayerHealth))]
public class PlayerLightView : MonoBehaviour
{
    [SerializeField] Renderer visor;                 // 通常時の色はマテリアルのまま
    [SerializeField] Renderer coilRing;
    [SerializeField] Color hitColor = new Color(1f, 0.12f, 0.1f);
    [SerializeField] float hitFlashTime = 0.5f;
    [SerializeField] float flashPerSec = 6f;
    [SerializeField] Color offColor = new Color(0.13f, 0.12f, 0.1f);

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    PlayerHealth health;
    MaterialPropertyBlock mpb;
    bool flashing;
    float flashStart;

    void Awake()
    {
        health = GetComponent<PlayerHealth>();
        mpb = new MaterialPropertyBlock();
    }

    void OnEnable()
    {
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    void OnDisable()
    {
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
    }

    void OnDamaged()
    {
        flashing = true;
        flashStart = Time.time;
    }

    void OnDied()
    {
        flashing = false;
        SetColor(visor, offColor);
        SetColor(coilRing, offColor);
    }

    void Update()
    {
        if (!flashing) return;

        float elapsed = Time.time - flashStart;
        flashing = elapsed < hitFlashTime;
        if (flashing && Mathf.Repeat(elapsed * flashPerSec, 1f) < 0.5f) SetColor(visor, hitColor);
        else visor.SetPropertyBlock(null); // マテリアルの色に戻す
    }

    void SetColor(Renderer target, Color color)
    {
        mpb.SetColor(BaseColorId, color);
        target.SetPropertyBlock(mpb);
    }
}
