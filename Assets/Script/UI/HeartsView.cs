using UnityEngine;
using UnityEngine.UI;

public class HeartsView : MonoBehaviour
{
    [SerializeField] PlayerHealth player;
    [SerializeField] Image[] hearts;     // 左から順に
    [SerializeField] Sprite fullSprite;
    [SerializeField] Sprite emptySprite;

    void OnEnable() => player.Damaged += Refresh;
    void OnDisable() => player.Damaged -= Refresh;

    void Start() => Refresh();

    void Refresh()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].sprite = i < player.Hearts ? fullSprite : emptySprite;
            hearts[i].enabled = i < player.MaxHearts;
        }
    }
}