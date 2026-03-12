using UnityEngine;
using Unity.VisualScripting;
using ImasconoVR;


[IncludeInSettings(true)]
[UnitTitle("Get Distance (Position)")]
[UnitSubtitle("Checks if obj is at a distance")]
[UnitCategory("ImasconoVR/CheckDistance")]

public class CheckDistancePosition : Unit
{
    [DoNotSerialize] 
    public ValueInput objectToCheck; // Input for the object to check
    public ValueInput desiredPosition; // Input for the desired position


    
    [DoNotSerialize]
    public ValueOutput distance;


    protected override void Definition()
    {
        // Define the input and output control triggers
        
        objectToCheck = ValueInput<GameObject>("objectToCheck", null);
        desiredPosition = ValueInput<Vector3>("desiredPosition", Vector3.zero);

        distance = ValueOutput<float>("distance", OnInputTrigger);

    }

    private float OnInputTrigger(Flow flow)
    {
        // Get the GameObject from the flow
        GameObject obj = flow.GetValue<GameObject>(objectToCheck);
        Vector3 pos = flow.GetValue<Vector3>(desiredPosition);

        return Vector3.Distance(obj.transform.position, pos);
    }
}