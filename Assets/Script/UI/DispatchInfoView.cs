using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DispatchInfoView : MonoBehaviour
{
    [SerializeField] TargetSelector selector;
    [SerializeField] MetaAI metaAI;
    [SerializeField] Transform root;        // DispatchInfo（背景・アイコン・文字の親）
    [SerializeField] TextMeshPro label;
    [SerializeField] float heightOffset = 0.8f;

    const string EnoughColor = "#5AF2FF";   // 足りている：シアン
    const string ShortColor = "#FF5050";    // 足りない：赤

    readonly List<string> lines = new();
    Camera cam;

    void Awake() => cam = Camera.main;

    void LateUpdate()
    {
        EnemyHealth target = selector.Current;
        EnemyProfile profile = target != null ? target.GetComponent<EnemyProfile>() : null;

        bool show = profile != null;
        if (root.gameObject.activeSelf != show) root.gameObject.SetActive(show);
        if (!show) return;

        // 敵の頭上に置き、常にカメラの方を向ける
        Bounds bounds = target.GetComponent<Collider>().bounds;
        root.position = new Vector3(bounds.center.x, bounds.max.y + heightOffset, bounds.center.z);
        root.rotation = cam.transform.rotation;

        lines.Clear();
        AddLine(RobotType.Land, profile);
        AddLine(RobotType.Air, profile);
        label.text = string.Join("\n", lines);
    }

    void AddLine(RobotType type, EnemyProfile profile)
    {
        int required = profile.Stats.Required(type);
        if (required == 0) return; // その種類が不要な敵では、行を出さない

        int available = metaAI.CountAvailable(type);
        string color = available >= required ? EnoughColor : ShortColor;
        lines.Add($"<color={color}>{required}/{available}</color>");
    }
}