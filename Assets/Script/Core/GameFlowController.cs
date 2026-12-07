using System;
using UnityEngine;

public class GameFlowController : MonoBehaviour
{
    [SerializeField] PlayerHealth player;
    [SerializeField] EnemyHealth boss;
    [SerializeField] MatchTimer timer;

    public bool IsFinished { get; private set; }

    public event Action<GameResult> Finished;

    void OnEnable()
    {
        player.Died += OnPlayerDied;
        boss.Died += OnBossDied;
        timer.TimeUp += OnTimeUp;
    }

    void OnDisable()
    {
        player.Died -= OnPlayerDied;
        if (boss != null) boss.Died -= OnBossDied; // ボスは撃破時に消えるため
        timer.TimeUp -= OnTimeUp;
    }

    void OnBossDied() => Finish(GameResult.Clear);
    void OnPlayerDied() => Finish(GameResult.GameOver);
    void OnTimeUp() => Finish(GameResult.GameOver);

    // 勝ち負けは最初に起きた1回だけで確定する（同時に起きても二重にならない）
    void Finish(GameResult result)
    {
        if (IsFinished) return;

        IsFinished = true;
        timer.Stop();
        Debug.Log($"結果: {result}");
        Finished?.Invoke(result);
        Time.timeScale = 0f; // 仮：③でリザルト画面に置き換える
    }
}