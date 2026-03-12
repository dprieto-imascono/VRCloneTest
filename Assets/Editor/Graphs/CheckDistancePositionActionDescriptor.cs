using System;
using Unity.VisualScripting;
using UnityEngine;


[Descriptor(typeof(CheckDistancePositionAction))]
public class CheckDistancePositionActionDescriptor : UnitDescriptor<CheckDistancePositionAction>
{
    public CheckDistancePositionActionDescriptor(CheckDistancePositionAction unit) : base(unit) {}

    protected override void DefinedPort(IUnitPort port, UnitPortDescription description)
    {
        base.DefinedPort(port, description);

        switch (port.key)
        {
            case "inputTrigger":
                description.summary = "Trigger the check for distance between object A and object B.";
                break;

            case "objectToCheck":
                description.summary = "Object A.";
                break;

            case "desiredPosition":
                description.summary = "Position B";
                break;

            case "distanceToTrigger":
                description.summary = "Distance to trigger between object A and position B.";
                break;

////

            case "Further than distance":
                description.summary = "Event when distance is bigger than distance To Trigger";
                break;

            case "Equal to distance":
                description.summary = "Event when distance is equal than distance To Trigger";
                break;

            case "Nearer than distance":
                description.summary = "Event when distance is lower than distance To Trigger";
                break;

        }
    }
}