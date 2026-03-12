using UnityEngine;
using Unity.VisualScripting;
using ImasconoVR;


[IncludeInSettings(true)]
[UnitTitle("Check Grabbing")]
[UnitSubtitle("Checks if obj is being grabbed by player")]
[UnitCategory("ImasconoVR")]

public class CheckInHands : Unit
{
    [DoNotSerialize] 
    [PortLabelHidden]
    public ControlInput inputTrigger; // ControlInput port

    [DoNotSerialize] 
    [PortLabelHidden]
    public ControlOutput outputTrigger; // ControlOutput port
    
    [DoNotSerialize] 
    public ValueInput objectToGrab; // Input for the object to check

    [DoNotSerialize]
    public ControlOutput onGrab; // Output triggered when the object is grabbed

    [DoNotSerialize]
    public ControlOutput onRelease; // Output triggered when the object is released

    bool resultValue;
    bool lastState;

    protected override void Definition()
    {
        // Define the input and output control triggers
        inputTrigger = ControlInput("inputTrigger", OnInputTrigger);
        
        outputTrigger = ControlOutput("outputTrigger");
        onGrab = ControlOutput("onGrab"); // Output port for grab event
        onRelease = ControlOutput("onRelease"); // Output port for release event

        objectToGrab = ValueInput<GameObject>("objectToGrab", null);

        // Requirements and succession to set the flow
        Requirement(objectToGrab, inputTrigger);

        Succession(inputTrigger, outputTrigger);
        Succession(inputTrigger, onGrab);
        Succession(inputTrigger, onRelease);
    }

    private ControlOutput OnInputTrigger(Flow flow)
    {
        // Get the GameObject from the flow
        GameObject grabbedObject = flow.GetValue<GameObject>(objectToGrab);

        if (grabbedObject != null)
        {
            // Check for Grabbable component
            Grabbable grabbable = grabbedObject.GetComponent<Grabbable>();
            if (grabbable != null)
            {
                // Check the grab state
                resultValue = StateMachineManager.instance.CheckInHands(grabbable);

                 if (resultValue) // Object was not grabbed before but is now grabbed
                 {
                     lastState = resultValue;
                     return onGrab;
                 }
                 else if (lastState && !resultValue) // Object was grabbed before but is now released
                 {
                     lastState = resultValue;
                     return onRelease;
                 }
            }
            else
            {
                resultValue = false;
            }
        }
        else
        {
            resultValue = false;
        }


        // Continue the flow
        return outputTrigger;
    }
}