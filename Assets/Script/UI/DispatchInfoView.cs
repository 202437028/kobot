using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DispatchInfoView : MonoBehaviour
{
    [SerializeField] TargetSelector selector;
    [SerializeField] MetaAI metaAI;
    [SerializeField] TextMeshPro label;
    [SerializeField] float heightOffset = 0.8f;

    readonly List<string> lines = new();
    Camera cam;

    void Awake() => cam = Camera.main;

    void LateUpdate()
    {
        EnemyHealth target = selector.Current;
        EnemyProfile profile = target != null ? target.GetComponent<EnemyProfile>() : null;

        bool show = profile != null;
        if (label.gameObject.activeSelf != show) label.gameObject.SetActive(show);
        if (!show) return;

        // 敵の頭上に置き、常にカメラの方を向ける
        Bounds bounds = target.GetComponent<Collider>().bounds;
        label.transform.position = new Vector3(bounds.center.x, bounds.max.y + heightOffset, bounds.center.z);
        label.transform.rotation = cam.transform.rotation;

        lines.Clear();
        AddLine(RobotType.Land, "LAND", profile);
        AddLine(RobotType.Air, "AIR", profile);
        label.text = string.Join("\n", lines);
    }

    void AddLine(RobotType type, string name, EnemyProfile profile)
    {
        int required = profile.Stats.Required(type);
        if (required == 0) return; // その種類が不要な敵では、行を出さない

        int available = metaAI.CountAvailable(type);
        string color = available >= required ? "#FFFFFF" : "#FF5050"; // 足りなければ赤
        lines.Add($"<color={color}>{name} {required}/{available}</color>");
    }
}