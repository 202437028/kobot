using UnityEngine;
using UnityEngine.EventSystems;

// パネルが表示されたら最初のボタンを選び、選択が外れても選び直す（キーボードだけで操作できるように）
public class MenuFocus : MonoBehaviour
{
    [SerializeField] GameObject firstSelected;

    GameObject lastSelected;

    void OnEnable()
    {
        lastSelected = firstSelected;
        Select(firstSelected);
    }

    void Update()
    {
        EventSystem es = EventSystem.current;
        if (es == null) return;

        GameObject current = es.currentSelectedGameObject;
        if (current != null && current.activeInHierarchy)
        {
            lastSelected = current;
            return;
        }

        // 何も選ばれていない → 直前に選んでいたボタンへ戻す（なければ最初のボタン）
        Select(lastSelected != null && lastSelected.activeInHierarchy ? lastSelected : firstSelected);
    }

    public static void Select(GameObject target)
    {
        if (EventSystem.current == null || target == null) return;
        EventSystem.current.SetSelectedGameObject(target);
    }
}