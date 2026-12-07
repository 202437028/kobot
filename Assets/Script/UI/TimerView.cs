using TMPro;
using UnityEngine;

public class TimerView : MonoBehaviour
{
    [SerializeField] MatchTimer timer;
    [SerializeField] TextMeshProUGUI label;
    [SerializeField] float warningTime = 30f; // 残りがこれ以下で赤くする

    int lastShownSeconds = -1;

    void Update()
    {
        int seconds = Mathf.CeilToInt(timer.Remaining);
        if (seconds == lastShownSeconds) return; // 秒が変わったときだけ書き換える

        lastShownSeconds = seconds;
        label.text = $"{seconds / 60}:{seconds % 60:00}";
        label.color = timer.Remaining <= warningTime ? Color.red : Color.white;
    }
}