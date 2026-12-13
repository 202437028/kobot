using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerCommand : MonoBehaviour
{
    [SerializeField] InputActionReference gatherAction;
    [FormerlySerializedAs("debugReleaseAction")]
    [SerializeField] InputActionReference attackAction; // レティクルの敵へ突撃
    [SerializeField] TargetSelector targetSelector;
    [SerializeField] float gatherRadius = 6f;
    [SerializeField] LayerMask robotLayer;

    readonly Collider[] hits = new Collider[64];

    public event Action Gathered;  // 集合の号令を出した
    public event Action Attacked;  // 突撃の号令を出した

    void OnEnable()
    {
        if (gatherAction == null || attackAction == null || targetSelector == null)
        {
            Debug.LogError("PlayerCommand: Inspectorの割り当てが不足しています", this);
            enabled = false;
            return;
        }
        gatherAction.action.Enable();
        attackAction.action.Enable();
    }

    void OnDisable()
    {
        gatherAction?.action.Disable();
        attackAction?.action.Disable();
    }

    void Update()
    {
        if (gatherAction.action.WasPressedThisFrame()) { Gather(); Gathered?.Invoke(); }
        if (attackAction.action.WasPressedThisFrame()) { AttackCurrentTarget(); Attacked?.Invoke(); }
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

    [SerializeField] MetaAI metaAI;

    void AttackCurrentTarget()
    {
        EnemyHealth target = targetSelector.Current;
        if (target != null) metaAI.Dispatch(target.gameObject);
    }
}