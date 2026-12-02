using TMPro;
using UnityEngine;

public class HeartsView : MonoBehaviour
{
    [SerializeField] PlayerHealth player;
    [SerializeField] TextMeshProUGUI label;

    void OnEnable() => player.Damaged += Refresh;   // 購読と
    void OnDisable() => player.Damaged -= Refresh;  // 解除はペアで

    void Start() => Refresh();                      // 最初の表示だけStartで

    void Refresh() => label.text = $"HP {player.Hearts}/{player.MaxHearts}";
}