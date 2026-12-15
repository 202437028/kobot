using UnityEngine;

public class RobotSoundView : MonoBehaviour
{
    [SerializeField] Battery battery;
    [SerializeField] AudioClip depletedClip;
    [SerializeField] AudioClip rechargedClip;

    void OnEnable()
    {
        battery.Depleted += PlayDepleted;
        battery.Recharged += PlayRecharged;
    }

    void OnDisable()
    {
        battery.Depleted -= PlayDepleted;
        battery.Recharged -= PlayRecharged;
    }

    void PlayDepleted() => SoundPlayer.Play(depletedClip);
    void PlayRecharged() => SoundPlayer.Play(rechargedClip);
}