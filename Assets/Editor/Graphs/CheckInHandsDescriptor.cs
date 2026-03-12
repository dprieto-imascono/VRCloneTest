using System;
using Unity.VisualScripting;
using UnityEngine;


[Descriptor(typeof(CheckInHands))]
public class CheckInHandsDescriptor : UnitDescriptor<CheckInHands>
{
    public CheckInHandsDescriptor(CheckInHands unit) : base(unit) {}

    protected override void DefinedPort(IUnitPort port, UnitPortDescription description)
    {
        base.DefinedPort(port, description);

        Debug.Log(port.key);
        
        switch (port.key)
        {
            case "inputTrigger":
                description.summary = "Trigger the check for the object whether the object is being grabbed at the moment or not.";
                break;
            case "objectToGrab":
                description.summary = "Object being check.";
                break;
            case "onGrab":
                description.summary = "Event when the object is grabbed.";
                break;
            case "outputTrigger":
                description.summary = "Idle.";
                break;
            case "onRelease":
                description.summary = "Event when the objet is released.";
                break;
        }
    }
}