using System;
using System.Collections.Generic;
using UnityEngine;

public enum LockState
{
    Unlocked,
    Locked
}

[Serializable]
public class BoneTransform
{
    public string boneName;
    public Vector3 localPosition;
    public Quaternion localRotation;

    public BoneTransform(string name, Vector3 position, Quaternion rotation)
    {
        boneName = name;
        localPosition = position;
        localRotation = rotation;
    }
}

[Serializable]
[CreateAssetMenu(fileName = "NewHandPose", menuName = "HandPose/Pose", order = 1)]
public class HandPose : ScriptableObject
{
    public string poseName = "Edit this to create the bones ...";
    public string handName;

    public List<BoneTransform> boneTransforms = new List<BoneTransform>();
    public BoneTransform objectPosition;
    

    [Header("Lock States")]
    public LockState thumbLocked;
    [Space(5)]
    public LockState indexLocked, middleLocked, ringLocked, pinkyLocked;
}