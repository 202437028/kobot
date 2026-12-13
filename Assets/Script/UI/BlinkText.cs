using TMPro;
using UnityEngine;
// テキストを強調する
[RequireComponent(typeof(TMP_Text))]
public class BlinkText : MonoBehaviour
{
    [SerializeField] float speed = 2f;

    TMP_Text text;

    void Awake() => text = GetComponent<TMP_Text>();

    void Update()
    {
        Color c = text.color;
        c.a = 0.3f + 0.7f * Mathf.PingPong(Time.unscaledTime * speed, 1f);
        text.color = c;
    }
}