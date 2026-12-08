using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ResultView : MonoBehaviour
{
    [SerializeField] GameFlowController flow;
    [SerializeField] GameObject panel;           // 結果画面のルート（最初は非表示）
    [SerializeField] TextMeshProUGUI titleLabel;  // CLEAR / GAME OVER
    [SerializeField] InputActionReference retryAction;

    bool shown;

    void Awake() => panel.SetActive(false);

    void OnEnable()
    {
        flow.Finished += Show;
        retryAction.action.Enable();
    }

    void OnDisable()
    {
        flow.Finished -= Show;
        retryAction.action.Disable();
    }

    void Show(GameResult result)
    {
        shown = true;
        panel.SetActive(true);
        titleLabel.text = result == GameResult.Clear ? "CLEAR!" : "GAME OVER";
        titleLabel.color = result == GameResult.Clear ? Color.yellow : Color.red;
    }

    void Update()
    {
        if (!shown || !retryAction.action.WasPressedThisFrame()) return;

        Time.timeScale = 1f; // 止めた時間を戻してから読み込み直す
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}