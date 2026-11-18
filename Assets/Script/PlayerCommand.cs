using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCommand : MonoBehaviour
{
    [SerializeField] InputActionReference gatherAction;
    [SerializeField] InputActionReference debugReleaseAction; // 仮：最寄りの敵へ全員突撃
    [SerializeField] float gatherRadius = 6f;
    [SerializeField] float attackSearchRadius = 15f;
    [SerializeField] LayerMask robotLayer;
    [SerializeField] LayerMask enemyLayer;

    readonly Collider[] hits = new Collider[64];

    void OnEnable()
    {
        if (gatherAction == null || debugReleaseAction == null)
        {
            Debug.LogError("PlayerCommand: Input Actionが未割り当てです", this);
            enabled = false;
            return;
        }
        gatherAction.action.Enable();
        debugReleaseAction.action.Enable();
    }

    void OnDisable()
    {
        gatherAction?.action.Disable();
        debugReleaseAction?.action.Disable();
    }

    void Update()
    {
        if (gatherAction.action.WasPressedThisFrame()) Gather();
        if (debugReleaseAction.action.WasPressedThisFrame()) DebugAttackNearest();
    }

    void Gather()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, gatherRadius, hits, robotLayer);
        for (int i = 0; i < count; i++)
        {
            RobotUnit robot = hits[i].GetComponentInParent<RobotUnit>();
            if (robot != null) robot.SetMode(RobotMode.Follow);
        }
    }

    void DebugAttackNearest()
    {
        GameObject nearest = FindNearestEnemy();
        if (nearest == null) return;

        foreach (RobotUnit robot in FindObjectsByType<RobotUnit>(FindObjectsSortMode.None))
        {
            if (robot.Mode == RobotMode.Follow) robot.AttackTarget(nearest);
        }
    }

    GameObject FindNearestEnemy()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, attackSearchRadius, hits, enemyLayer);

        GameObject nearest = null;
        float best = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            float d = (hits[i].transform.position - transform.position).sqrMagnitude;
            if (d < best)
            {
                best = d;
                nearest = hits[i].gameObject;
            }
        }
        return nearest;
    }
}