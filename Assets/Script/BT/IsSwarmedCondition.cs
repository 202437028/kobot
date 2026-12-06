using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[Condition(name: "Is Swarmed", story: "[Self] is swarmed", category: "Conditions", id: "7c2e9a41b5d84f0e93a6c1d2e8f4b07a")]
public partial class IsSwarmedCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    EnemySwarmSensor sensor;

    public override bool IsTrue()
    {
        if (sensor == null) sensor = Self.Value.GetComponent<EnemySwarmSensor>();
        return sensor != null && sensor.ShouldSweep;
    }
}