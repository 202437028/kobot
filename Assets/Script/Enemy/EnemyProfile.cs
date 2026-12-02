using UnityEngine;

public class EnemyProfile : MonoBehaviour
{
    [SerializeField] EnemyStats stats;
    public EnemyStats Stats => stats;
}