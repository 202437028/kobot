using UnityEngine;

// 給電範囲の点線（InnerRing）と矢印（Arrows）をゆっくり回す。表示専用
public class ChargeRingSpin : MonoBehaviour
{
    [SerializeField] Transform innerRing;
    [SerializeField] Transform arrows;
    [SerializeField] float innerRingSpeed = 20f; // 度/秒。プラスで上から見て時計回り、マイナスで逆回り
    [SerializeField] float arrowsSpeed = -12f;

    float innerRingAngle;
    float arrowsAngle;

    // プレイヤーの向きが決まった後に、ワールドの向きで上書きする
    // （親のプレイヤーが振り向いても、輪は一緒に振り回されない）
    void LateUpdate()
    {
        innerRingAngle = Mathf.Repeat(innerRingAngle + innerRingSpeed * Time.deltaTime, 360f);
        arrowsAngle = Mathf.Repeat(arrowsAngle + arrowsSpeed * Time.deltaTime, 360f);
        innerRing.rotation = Quaternion.Euler(0f, innerRingAngle, 0f);
        arrows.rotation = Quaternion.Euler(0f, arrowsAngle, 0f);
    }
}
