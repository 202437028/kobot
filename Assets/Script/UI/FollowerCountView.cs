using TMPro;
using UnityEngine;

public class FollowerCountView : MonoBehaviour
{
    [SerializeField] RobotFormation formation;
    [SerializeField] TextMeshProUGUI label;

    void OnEnable() => formation.Changed += Refresh;
    void OnDisable() => formation.Changed -= Refresh;

    void Start() => Refresh();

    void Refresh() => label.text = $"×{formation.Members.Count}";
}