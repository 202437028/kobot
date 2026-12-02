using TMPro;
using UnityEngine;

public class AlertIcon : MonoBehaviour
{
    [SerializeField] EnemyUnit unit;
    [SerializeField] TextMeshPro icon;  // 子に置いた3D版TextMeshPro（中身は「!」）
    [SerializeField] float showTime = 1.5f;

    float hideAt;
    Camera cam;

    void Awake()
    {
        cam = Camera.main;
        icon.gameObject.SetActive(false);
    }

    void OnEnable() => unit.Alerted += Show;
    void OnDisable() => unit.Alerted -= Show;

    void Show()
    {
        icon.gameObject.SetActive(true);
        hideAt = Time.time + showTime;
    }

    void LateUpdate()
    {
        if (!icon.gameObject.activeSelf) return;

        icon.transform.rotation = cam.transform.rotation;
        if (Time.time >= hideAt) icon.gameObject.SetActive(false);
    }
}