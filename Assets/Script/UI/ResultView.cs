using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultView : MonoBehaviour
{
    [SerializeField] GameFlowController flow;
    [SerializeField] GameObject panel;           // 結果画面のルート（最初は非表示）
    [SerializeField] TextMeshProUGUI titleLabel;  // CLEAR / GAME OVER

    void Awake() => panel.SetActive(false);

    void OnEnable() => flow.Finished += Show;
    void OnDisable() => flow.Finished -= Show;

    void Show(GameResult result)
    {
        panel.SetActive(true); // パネルの MenuFocus が「RETRY」を選ぶ
        titleLabel.text = result == GameResult.Clear ? "CLEAR!" : "GAME OVER";
        titleLabel.color = result == GameResult.Clear ? Color.yellow : Color.red;
    }

    // 以下はボタンの On Click から呼ぶ
    public void Retry() => Load(SceneNames.Game);
    public void BackToTitle() => Load(SceneNames.Title);

    void Load(string scene)
    {
        Time.timeScale = 1f; // 止めた時間を戻してから読み込む
        SceneManager.LoadScene(scene);
    }
}