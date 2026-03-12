using System.Collections.Generic;
using ImasconoVR;
using UnityEngine;

public class HandPoseController : MonoBehaviour
{
    public HandPose handPoseData;
    public HandController hand;

    public string poseName;

    public GameObject objectToHold;

    void Awake()
    {
        if (handPoseData != null)
        {
           SetPose(handPoseData, hand, null);
        }
    }

    public void SetPose(HandPose pose, HandController hand, GameObject objectToHold)
    {
        if (pose == null) return;

        transform.GetChild(0).GetChild(0).gameObject.GetComponent<SkinnedMeshRenderer>().material.SetColor("_InnerColor", hand.GetInnerColorOfHand());
        transform.GetChild(0).GetChild(0).gameObject.GetComponent<SkinnedMeshRenderer>().material.SetColor("_InnerColor", hand.GetOutterColorOfHand());

        handPoseData = pose;
        this.hand = hand;
        this.objectToHold = objectToHold;

        poseName = pose.poseName;

        objectToHold.transform.SetParent(hand.attachablePoint.transform);
        objectToHold.transform.localPosition = handPoseData.objectPosition.localPosition;
        objectToHold.transform.localRotation = handPoseData.objectPosition.localRotation;

        ApplyPose();
    }

    void ApplyPose()
    {
        if (handPoseData == null) return;

        List<Transform> bones = new List<Transform>(GetComponentsInChildren<Transform>(true));
        foreach (BoneTransform boneTransform in handPoseData.boneTransforms)
        {
            Transform bone = bones.Find((b) => boneTransform.boneName == b.name);

            if (bone != null)
            {
                Debug.Log($"Applying {boneTransform.boneName} to {boneTransform.localPosition}, {boneTransform.localRotation} found bone: {bone.name}");
                Debug.Log($"Applying {boneTransform.boneName} to {bone.name}");
                bone.localPosition = boneTransform.localPosition;
                bone.localRotation = boneTransform.localRotation;
            }
        }

        transform.position = hand.transform.position;
        transform.rotation = hand.transform.rotation;

        transform.GetChild(0).GetChild(1).localPosition = hand.transform.GetChild(0).GetChild(1).localPosition;
        transform.GetChild(0).GetChild(1).localRotation = hand.transform.GetChild(0).GetChild(1).localRotation;
    }

    void Update()
    {
        ApplyPose();
    }
}