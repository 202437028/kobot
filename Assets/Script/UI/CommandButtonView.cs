using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class CommandButtonView : MonoBehaviour
{
    enum Command { Gather, Attack }

    [SerializeField] PlayerCommand player;
    [SerializeField] Command command;
    [SerializeField] CanvasGroup group;
    [SerializeField] InputActionReference action;  // キー表示用
    [SerializeField] TextMeshProUGUI keyLabel;

    [SerializeField] float idleAlpha = 0.4f;
    [SerializeField] float pressedScale = 1.15f;
    [SerializeField] float holdTime = 0.25f;   // 光ったままの時間
    [SerializeField] float fadeSpeed = 4f;     // 元に戻る速さ

    float holdTimer;

    void OnEnable()
    {
        if (command == Command.Attack) player.Attacked += Flash;
        else player.Gathered += Flash;
    }

    void OnDisable()
    {
        if (command == Command.Attack) player.Attacked -= Flash;
        else player.Gathered -= Flash;
    }

    void Start()
    {
        group.alpha = idleAlpha;
        if (action != null && keyLabel != null)
            keyLabel.text = KeyboardKeyName(action.action);
    }

    // キーボードに割り当てられた最初のキー名を返す
    static string KeyboardKeyName(InputAction inputAction)
    {
        var bindings = inputAction.bindings;
        for (int i = 0; i < bindings.Count; i++)
        {
            if (bindings[i].effectivePath.StartsWith("<Keyboard>"))
                return inputAction.GetBindingDisplayString(i);
        }
        return "";
    }

    void Flash()
    {
        holdTimer = holdTime;
        group.alpha = 1f;
        transform.localScale = Vector3.one * pressedScale;
    }

    void Update()
    {
        if (holdTimer > 0f) { holdTimer -= Time.deltaTime; return; }
        float step = fadeSpeed * Time.deltaTime;
        group.alpha = Mathf.MoveTowards(group.alpha, idleAlpha, step);
        transform.localScale = Vector3.MoveTowards(transform.localScale, Vector3.one, step);
    }
}