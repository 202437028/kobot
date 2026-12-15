using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundPlayer : MonoBehaviour
{
    static SoundPlayer instance;

    [SerializeField] float minInterval = 0.05f; // 同じ音の連打を間引く

    AudioSource source;
    readonly Dictionary<AudioClip, float> lastPlayed = new();

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Debug.LogWarning("SoundPlayerがシーンに2つあります", this);
            Destroy(gameObject);
            return;
        }
        instance = this;
        source = GetComponent<AudioSource>();
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (instance == null || clip == null) return;
        instance.PlayInternal(clip, volume);
    }

    // シーンを切り替えても最後まで鳴らす（決定音など）
    public static void PlayDetached(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        var go = new GameObject($"OneShot_{clip.name}");
        DontDestroyOnLoad(go);
        go.AddComponent<AudioSource>().PlayOneShot(clip, volume);
        Destroy(go, clip.length);
    }

    void PlayInternal(AudioClip clip, float volume)
    {
        float now = Time.unscaledTime; // リザルト中（timeScale 0）でも進む時間
        if (lastPlayed.TryGetValue(clip, out float time) && now - time < minInterval) return;
        lastPlayed[clip] = now;
        source.PlayOneShot(clip, volume);
    }
}