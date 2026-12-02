using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class EnemyPurge : MonoBehaviour
{
    [SerializeField] GameObject robotPrefab;
    [SerializeField] int robotCount = 1;
    [SerializeField] float spreadRadius = 1f;

    EnemyHealth health;

    void Awake() => health = GetComponent<EnemyHealth>();
    void OnEnable() => health.Died += Purge;
    void OnDisable() => health.Died -= Purge;

    void Purge()
    {
        Vector3 center = transform.position;
        float y = robotPrefab.transform.position.y; // ロボットの本来の高さで出す

        for (int i = 0; i < robotCount; i++)
        {
            Vector2 offset = Random.insideUnitCircle * spreadRadius;
            Vector3 pos = new Vector3(center.x + offset.x, y, center.z + offset.y);

            GameObject robot = Instantiate(robotPrefab, pos, Quaternion.identity);
            robot.GetComponent<Battery>().Deplete();
        }
        Destroy(gameObject);
    }
}