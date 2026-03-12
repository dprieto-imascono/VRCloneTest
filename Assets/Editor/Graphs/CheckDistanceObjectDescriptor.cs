using System;
using Unity.VisualScripting;
using UnityEngine;


[Descriptor(typeof(CheckDistanceObject))]
public class CheckDistanceObjectDescriptor : UnitDescriptor<CheckDistanceObject>
{
    public CheckDistanceObjectDescriptor(CheckDistanceObject unit) : base(unit) {}

    protected override void DefinedPort(IUnitPort port, UnitPortDescription description)
    {
        base.DefinedPort(port, description);

        Debug.Log(port.key);
        
        switch (port.key)
        {
            case "objectToCheck":
                description.summary = "Object A";
                break;
            case "desiredPosition":
                description.summary = "Position B";
                break;
            case "distance":
                description.summary = "Distance between object A and position B.";
                break;
        }
    }
}