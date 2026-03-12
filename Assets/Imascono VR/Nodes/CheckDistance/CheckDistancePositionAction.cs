using UnityEngine;
using Unity.VisualScripting;


[IncludeInSettings(true)]
[UnitTitle("Check Distance (Position)")]
[UnitSubtitle("Checks if obj is at a distance")]
[UnitCategory("ImasconoVR/CheckDistance")]

public class CheckDistancePositionAction : Unit
{
    [DoNotSerialize] 
    [PortLabelHidden]
    public ControlInput inputTrigger; // ControlInput port

    [DoNotSerialize] 
    public ValueInput objectToCheck; // Input for the object to check
    public ValueInput desiredPosition; // Input for the desired position
    public ValueInput distanceToTrigger; // Input for distance required


    [DoNotSerialize] 
    public ControlOutput bigger; // ControlOutput port
    [DoNotSerialize] 
    public ControlOutput equal; // ControlOutput port
    [DoNotSerialize] 
    public ControlOutput lower; // ControlOutput port


    protected override void Definition()
    {
        // Define the input and output control triggers
        inputTrigger = ControlInput("inputTrigger", OnInputTrigger);
        
        bigger = ControlOutput("Further than distance");
        equal = ControlOutput("Equal to distance");
        lower = ControlOutput("Nearer than distance");

        objectToCheck = ValueInput<GameObject>("objectToCheck", null);
        desiredPosition = ValueInput<Vector3>("desiredPosition", Vector3.zero);
        distanceToTrigger = ValueInput<float>("distanceToTrigger", 0f);


        // Requirements and succession to set the flow
        Requirement(objectToCheck, inputTrigger);

        Succession(inputTrigger, bigger);
        Succession(inputTrigger, equal);
        Succession(inputTrigger, lower);
    }

    private ControlOutput OnInputTrigger(Flow flow)
    {
        // Get the GameObject from the flow
        GameObject obj = flow.GetValue<GameObject>(objectToCheck);
        Vector3 pos = flow.GetValue<Vector3>(desiredPosition);
        float maxDistance = flow.GetValue<float>(distanceToTrigger);

        float resultValue = Vector3.Distance(obj.transform.position, pos);
        
        if (resultValue < maxDistance)
        {
            return lower;
        }
        else if (resultValue == maxDistance)
        {
            return equal;
        }
        else
        {
            return bigger;
        }

    }
}