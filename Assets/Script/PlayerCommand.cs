using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCommand : MonoBehaviour
{
    [SerializeField] InputActionReference gatherAction;
    [SerializeField] InputActionReference debugReleaseAction; // ！！仮置き突撃の代わりに全員を隊列から外す！！
    [SerializeField] float gatherRadius = 6f;
    [SerializeField] LayerMask robotLayer;

    readonly Collider[] hits = new Collider[64];

    void OnEnable()
    {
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
        if (debugReleaseAction.action.WasPressedThisFrame()) DebugReleaseAll();
    }

    void Gather()
    {
        int count = Physics.OverlapSphereNonAlloc(transform.position, gatherRadius, hits, robotLayer);
        for (int i = 0; i < count; i++)
        {
            if (hits[i].TryGetComponent(out RobotUnit robot))
                robot.SetMode(RobotMode.Follow);
        }
    }

    void DebugReleaseAll()
    {
        foreach (RobotUnit robot in FindObjectsByType<RobotUnit>(FindObjectsSortMode.None))
            robot.SetMode(RobotMode.Attack);
    }
}