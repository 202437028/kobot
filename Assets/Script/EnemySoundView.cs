using UnityEngine;

public class EnemySoundView : MonoBehaviour
{
    [SerializeField] EnemyHealth health;
    [SerializeField] EnemyUnit unit;
    [SerializeField] EnemyTelegraph telegraph;
    [SerializeField] AudioClip damagedClip;
    [SerializeField] AudioClip diedClip;
    [SerializeField] AudioClip alertedClip;
    [SerializeField] AudioClip telegraphClip;

    void OnEnable()
    {
        health.Damaged += PlayDamaged;
        health.Died += PlayDied;
        unit.Alerted += PlayAlerted;
        telegraph.Started += PlayTelegraph;
    }

    void OnDisable()
    {
        health.Damaged -= PlayDamaged;
        health.Died -= PlayDied;
        unit.Alerted -= PlayAlerted;
        telegraph.Started -= PlayTelegraph;
    }

    // とどめの一撃は撃破音だけにする（被弾音と重ねない）
    void PlayDamaged()
    {
        if (!health.IsDead) SoundPlayer.Play(damagedClip);
    }

    void PlayDied() => SoundPlayer.Play(diedClip);

    // 仲間から伝わった警戒では鳴らさない（何体も同時に鳴るのを防ぐ）
    void PlayAlerted()
    {
        if (!unit.AlertedByAlly) SoundPlayer.Play(alertedClip);
    }

    void PlayTelegraph() => SoundPlayer.Play(telegraphClip);
}