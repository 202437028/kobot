using UnityEngine;

public class GameOverHandler : MonoBehaviour
{
    [SerializeField] PlayerHealth player;

    void OnEnable() => player.Died += OnPlayerDied;
    void OnDisable() => player.Died -= OnPlayerDied;

    void OnPlayerDied()
    {
        Debug.Log("GAME OVER");
        Time.timeScale = 0f; // 仮：M4でリザルト画面に置き換える
    }
}