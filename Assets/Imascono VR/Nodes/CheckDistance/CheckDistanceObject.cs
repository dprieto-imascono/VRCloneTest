using UnityEngine;
using Unity.VisualScripting;

[IncludeInSettings(true)]
[UnitTitle("Get Distance (Object)")]
[UnitSubtitle("Checks if obj is at a distance")]
[UnitCategory("ImasconoVR/CheckDistance")]
public class CheckDistanceObject : Unit
{
    [DoNotSerialize] 
    public ValueInput objectToCheck; // Input for the object to check
    public ValueInput desiredPosition; // Input for the desired position

    [DoNotSerialize]
    public ValueOutput distance;


    float resultValue;

    protected override void Definition()
    {
        // Define the input and output control triggers
        

        objectToCheck = ValueInput<GameObject>("objectToCheck", null);
        desiredPosition = ValueInput<GameObject>("desiredPosition", null);

        distance = ValueOutput<float>("distance", OnInputTrigger);
    }

    private float OnInputTrigger(Flow flow)
    {
        // Get the GameObject from the flow
        GameObject obj = flow.GetValue<GameObject>(objectToCheck);
        GameObject pos = flow.GetValue<GameObject>(desiredPosition);

        resultValue = Vector3.Distance(obj.transform.position, pos.transform.position);
        
        return resultValue;

    }
}