using UnityEngine;

// 斜め上から一定の角度でプレイヤーを追いかける（向きは固定し、位置だけ追従する）
public class FollowCamera : MonoBehaviour
{
    [SerializeField] Transform target;              // Player
    [SerializeField] float distance = 14f;          // 注視点からの距離
    [SerializeField, Range(20f, 89f)] float pitch = 55f; // 見下ろす角度
    [SerializeField] float smoothTime = 0.15f;      // 小さいほどぴったり追従する

    Vector3 velocity;

    void Start()
    {
        transform.rotation = Quaternion.Euler(pitch, 0f, 0f);
        transform.position = DesiredPosition(); // 開始時は一瞬で合わせる
    }

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = Vector3.SmoothDamp(transform.position, DesiredPosition(), ref velocity, smoothTime);
    }

    // 注視点（プレイヤー）から、カメラの向きの逆方向へ distance 離れた位置
    Vector3 DesiredPosition() => target.position - transform.forward * distance;

    // Inspectorで値を変えたら、すぐ向きに反映する（再生していなくても確認できる）
    void OnValidate() => transform.rotation = Quaternion.Euler(pitch, 0f, 0f);
}