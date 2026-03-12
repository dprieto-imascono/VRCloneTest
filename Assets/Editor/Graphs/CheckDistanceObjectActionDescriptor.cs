using System;
using Unity.VisualScripting;
using UnityEngine;


[Descriptor(typeof(CheckDistanceObjectAction))]
public class CheckDistanceObjectActionDescriptor : UnitDescriptor<CheckDistanceObjectAction>
{
    public CheckDistanceObjectActionDescriptor(CheckDistanceObjectAction unit) : base(unit) {}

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
                description.summary = "Object B";
                break;

            case "distanceToTrigger":
                description.summary = "Distance to trigger between object A and object B.";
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