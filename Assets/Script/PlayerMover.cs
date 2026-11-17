using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    [SerializeField] InputActionReference moveAction; // InputSystem_Actions の Player/Move を割り当て
    [SerializeField] float speed = 5f;
    [SerializeField] float turnSpeed = 720f; // 度/秒

    CharacterController controller;

    // レティクルの対象選択で使用
    public Vector3 Facing => transform.forward;

    void Awake() => controller = GetComponent<CharacterController>();
    void OnEnable() => moveAction.action.Enable();
    void OnDisable() => moveAction.action.Disable();

    void Update()
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 dir = new Vector3(input.x, 0f, input.y);

        controller.SimpleMove(dir * speed); // 重力込み、deltaTimeは内部で処理

        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, target, turnSpeed * Time.deltaTime);
        }
    }
}