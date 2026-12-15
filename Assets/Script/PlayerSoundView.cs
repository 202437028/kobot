using UnityEngine;

public class PlayerSoundView : MonoBehaviour
{
    [SerializeField] PlayerCommand command;
    [SerializeField] PlayerHealth health;
    [SerializeField] AudioClip gatheredClip;
    [SerializeField] AudioClip attackedClip;
    [SerializeField] AudioClip damagedClip;

    void OnEnable()
    {
        command.Gathered += PlayGathered;
        command.Attacked += PlayAttacked;
        health.Damaged += PlayDamaged;
    }

    void OnDisable()
    {
        command.Gathered -= PlayGathered;
        command.Attacked -= PlayAttacked;
        health.Damaged -= PlayDamaged;
    }

    void PlayGathered() => SoundPlayer.Play(gatheredClip);
    void PlayAttacked() => SoundPlayer.Play(attackedClip);
    void PlayDamaged() => SoundPlayer.Play(damagedClip);
}