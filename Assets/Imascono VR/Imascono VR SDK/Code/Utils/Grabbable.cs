using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace ImasconoVR
{
    //Will only detect colliders with triger enabled
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(BoxCollider))]

    public class Grabbable : MonoBehaviour
    {
        List<Finger> fingers = new List<Finger>();

        public bool hasGravity;
        public bool isSticky = false;
        public bool setToPosition = false;

        public Transform positionToSet;

        [Space]
        [Header("__________")]
        public bool beingGrabbed;

        [Serializable]
        public class Event : UnityEvent { }
        public Event OnGrab;
        public Event OnUpdate;
        public Event OnRelease;

        //On Start
        bool onHover = false;

        HandController handGrabbing;
        Transform previousParent;


        public bool freeGrab = true;
        public List<HandPose> handPoses = new List<HandPose>();
        HandPose currentPose;



        private void Start()
        {
            handGrabbing = null;

            GetComponent<Rigidbody>().useGravity = hasGravity;
            GetComponent<Rigidbody>().isKinematic = !hasGravity;
            GetComponent<Collider>().isTrigger = true;

            previousParent = transform.parent;
        }

        [HideInInspector]
        bool lastTickGrabbed = false;

        public void Update()
        {
#if UNITY_EDITOR

            if (!lastTickGrabbed && beingGrabbed)
            {
                GrabInHand(HandsManager.instance.leftHand);
                lastTickGrabbed = true;
            }
            else if (lastTickGrabbed && !beingGrabbed)
            {
                EndGrabbing();
                lastTickGrabbed = false;
            }

#endif

            if (beingGrabbed)
            {
                OnUpdate.Invoke();
            }
        }


        /// <summary> Used in editor
        /// </summary>
        public void GrabInHand()
        {
            GrabInHand(HandsManager.instance.leftHand);
        }


        private void GrabInHand(HandController hand)
        {
            if (hand.isObjectGrabbed(this)) return;

            if (!freeGrab)
            {
                //Check what pose match better
                GetPoseBasedOnHand(hand);
            }

            handGrabbing = hand;

            OnGrab?.Invoke();

            beingGrabbed = true;

            //Set object as child of hand
            transform.SetParent(hand.attachablePoint.transform);

            //Set position and rotation to the attachable point
            if (setToPosition)
            {
                try
                {
                    transform.position = positionToSet.position;
                    transform.rotation = positionToSet.rotation;
                }
                catch (Exception)
                {
                    Debug.LogError("[VR SDK] Grabbable: 'positionToSet' variable is not set");
                }
            }

            hand.AddToGrabbedObjects(this);
        }

        private HandPose GetPoseBasedOnHand(HandController hand)
        {
            if (handPoses.Count == 0) return null;

            //Find the best pose based on the hand
            HandPose bestPose = null;
            float bestScore = float.MaxValue;

            foreach (HandPose pose in handPoses)
            {
                float score = CalculatePoseScore(pose, hand);
                if (score < bestScore)
                {
                    bestScore = score;
                    bestPose = pose;
                }
            }

            if (bestPose != null)
            {
                // ApplyPose(bestPose, hand);
            }

            return bestPose;
        }

        public float CalculatePoseScore(HandPose pose, HandController hand)
        {
            // Implement your scoring logic here
            // Example: Compare the hand's position to the pose's target position
            if (pose == null || hand == null) return float.MaxValue;

            Debug.Log($"Calculating score for pose: {pose.poseName}: {hand.transform.GetChild(0).position} {pose.boneTransforms[0].localPosition}");
            float positionScore = Vector3.Distance(hand.transform.GetChild(0).position, pose.boneTransforms[0].localPosition);

            // Weighted sum (you can adjust weights as needed)
            return positionScore;
        }

        public void EndGrabbing()
        {
            beingGrabbed = false;

            if (isSticky) return;

            transform.SetParent(previousParent);

            OnRelease?.Invoke();

            handGrabbing.RemoveFromGrabbedObjects(this);
        }

        public void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Finger"))
            {
                ///Used for onHover state
                if (fingers.IndexOf(other.GetComponent<Finger>()) < 0)
                {
                    fingers.Add(other.GetComponent<Finger>());
                }

                if (!onHover)
                {
                    onHover = true;
                }

                HandController hand = other.GetComponent<Finger>().hand;

                if (!hand.isGrabing)
                {
                    Debug.Log("Grabbable: Hand Not Grabbing");

                    return;
                }

                GrabInHand(hand);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (other.CompareTag("Finger"))
            {
                HandController hand = other.GetComponent<Finger>().hand;

                if (!hand.isGrabing)
                {
                    Debug.Log("Grabbable: Hand Not Grabbing");
                    return;
                }

                GrabInHand(hand);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Finger")) return;

            fingers.Remove(other.GetComponent<Finger>());

            onHover = fingers.Count != 0;

        }
    }
}