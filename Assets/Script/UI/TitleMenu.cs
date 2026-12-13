using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TitleMenu : MonoBehaviour
{
    [SerializeField] GameObject mainMenu;        // START・HOW TO PLAY のボタンのまとまり
    [SerializeField] GameObject howToPanel;      // 遊び方の板
    [SerializeField] GameObject howToButton;     // 遊び方を閉じたとき、選択を戻す先
    [SerializeField] InputActionReference cancelAction; // UI/Cancel（Esc）

    void Awake()
    {
        Time.timeScale = 1f; // リザルトで止めた時間を、念のため戻しておく
        howToPanel.SetActive(false);
        mainMenu.SetActive(true);
    }

    // UIマップは EventSystem も使っているので、Disable はしない
    void OnEnable() => cancelAction.action.Enable();

    void Update()
    {
        if (howToPanel.activeSelf && cancelAction.action.WasPressedThisFrame()) CloseHowTo();
    }

    // 以下はボタンの On Click から呼ぶ
    public void StartGame() => SceneManager.LoadScene(SceneNames.Game);

    public void OpenHowTo()
    {
        mainMenu.SetActive(false);
        howToPanel.SetActive(true);
    }

    public void CloseHowTo()
    {
        howToPanel.SetActive(false);
        mainMenu.SetActive(true);
        MenuFocus.Select(howToButton); // 閉じたら「HOW TO PLAY」に選択を戻す
    }
}