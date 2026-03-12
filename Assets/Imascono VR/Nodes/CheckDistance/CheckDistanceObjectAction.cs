using UnityEngine;
using Unity.VisualScripting;
using ImasconoVR;


[IncludeInSettings(true)]
[UnitTitle("Check Distance (Object)")]
[UnitSubtitle("Checks if obj is at a distance")]
[UnitCategory("ImasconoVR/CheckDistance")]

public class CheckDistanceObjectAction : Unit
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
    public ControlOutput lower; // Output triggered when the object is at a distanceToTrigger of the desiredPosition


    float resultValue;

    protected override void Definition()
    {
        // Define the input and output control triggers
        inputTrigger = ControlInput("inputTrigger", OnInputTrigger);
        
        bigger = ControlOutput("Further than distance");
        equal = ControlOutput("Equal to distance");
        lower = ControlOutput("Nearer than distance");

        objectToCheck = ValueInput<GameObject>("objectToCheck", null);
        desiredPosition = ValueInput<GameObject>("desiredPosition", null);
        distanceToTrigger = ValueInput<float>("distanceToTrigger", 0f);

        // Requirements and succession to set the flow
        Requirement(objectToCheck, inputTrigger);
        Requirement(desiredPosition, inputTrigger);


        Succession(inputTrigger, bigger);
        Succession(inputTrigger, equal);
        Succession(inputTrigger, lower);
    }

    private ControlOutput OnInputTrigger(Flow flow)
    {
        // Get the GameObject from the flow
        GameObject obj = flow.GetValue<GameObject>(objectToCheck);
        GameObject pos = flow.GetValue<GameObject>(desiredPosition);
        float maxDistance = flow.GetValue<float>(distanceToTrigger);

        resultValue = Vector3.Distance(obj.transform.position, pos.transform.position);
        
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