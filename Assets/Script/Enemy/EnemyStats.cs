using UnityEngine;

[CreateAssetMenu(menuName = "kobot/Enemy Stats")]
public class EnemyStats : ScriptableObject
{
    [SerializeField, Min(0)] int requiredLand = 3;
    [SerializeField, Min(0)] int requiredAir = 0;

    public int Required(RobotType type) => type == RobotType.Land ? requiredLand : requiredAir;
}