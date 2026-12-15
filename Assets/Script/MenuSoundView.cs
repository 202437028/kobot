using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class MenuSoundView : MonoBehaviour
{
    [SerializeField] InputActionReference submitAction; // UI/Submit（Enter）
    [SerializeField] AudioClip moveClip;
    [SerializeField] AudioClip decideClip;

    GameObject lastSelected;

    // UIマップは EventSystem も使っているので、Disable はしない
    void OnEnable() => submitAction.action.Enable();

    void Update()
    {
        EventSystem es = EventSystem.current;
        if (es == null) return;

        GameObject current = es.currentSelectedGameObject;

        // ボタンからボタンへ移ったときだけ鳴らす（パネルを開いた直後の自動選択では鳴らさない）
        if (current != lastSelected)
        {
            if (lastSelected != null && current != null) SoundPlayer.Play(moveClip);
            lastSelected = current;
        }

        if (current != null && submitAction.action.WasPressedThisFrame())
            SoundPlayer.PlayDetached(decideClip);
    }
}