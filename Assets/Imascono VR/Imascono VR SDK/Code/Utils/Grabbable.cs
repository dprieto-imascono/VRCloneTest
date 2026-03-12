using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace ImasconoVR
{
    
    //Will only detect colliders with triger enabled
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(BoxCollider))]
    [RequireComponent(typeof(Outline))]

    public class Grabbable : MonoBehaviour
    {
        List<Finger> fingers = new List<Finger>();

        public bool hasGravity;
        public bool mustReturnToInitial;
        public bool isSticky = false;

        [Tooltip("When Grabbed this object should start Rendering")]
        public bool renderWhenGrabbed;
        public MeshRenderer[] meshRenderer;

        [Space]
        [Header("__________")]
        public bool beingGrabbed;
        
        [Serializable]
        public class Event : UnityEvent { }
        public Event OnGrab;
        public Event OnUpdate;
        public Event OnRelease;

        [Space]
        [Tooltip("If checked, the object will set to hand + desiredPosition")]
        public bool setToPosition = false;
        [Tooltip("Added to hand position ")]
        public Vector3 desiredPosition;

        [Header("Outline (If null, it will get and use the one attached to this obj)")]
        public Outline outline;

        public bool displayTooFarPanel;
        [Header("Position of the 'Too Far' panel")]
        public Vector3 panelPosition;
        public float distanceToShowPanel;

        //Outline vars
        Color outlineColor = new Color(40f / 255, 116f / 255, 191f / 255, 255f / 255);
        Color grabbableColor = new Color(41f / 255, 52f / 255, 159f / 255, 255f / 255);

        float minOutlineSize = 6;
        float maxOutlineSize = 10;

        float desiredSize;

        //On Start
        Vector3 initialPosition;
        Quaternion initialRotation;
        Transform previousParent;
        bool onHover = false;

        //Audios
        static AudioClip grabAudio;
        static AudioClip hoverAudio;

        [SerializeField]
        Collider colliderTrigger;
        [SerializeField]
        Collider colliderGravity;

        HandController handGrabbing;

        private void Start()
        {
        
            handGrabbing = null;

            if (!grabAudio)
            {
                grabAudio = Resources.Load<AudioClip>("SFX/catch");
            }
            if (!hoverAudio)
            {
                hoverAudio = Resources.Load<AudioClip>("SFX/hover");
            }

            previousParent = transform.parent;
            initialPosition = transform.localPosition;
            initialRotation = transform.localRotation;

            Collider [] colliders = GetComponents<Collider>();
            if(colliders.Length > 1)
            {
                colliderTrigger = colliders[0];
                colliderGravity = colliders[1];
            }
            else{
                colliderTrigger = colliders[0];
            }

            GetComponent<Rigidbody>().useGravity = hasGravity;
            GetComponent<Rigidbody>().isKinematic = !hasGravity;

            GetComponent<Collider>().isTrigger = true;

            if (!outline)
                outline = GetComponent<Outline>();

            outline.OutlineColor = outlineColor;
            outline.OutlineWidth = minOutlineSize;

            desiredSize = minOutlineSize;
            StartCoroutine(nameof(OutineAnimation));
        }

        [HideInInspector]
        public bool lastTickGrabbed = false;

        public void Update()
        {
#if UNITY_EDITOR

            if (!lastTickGrabbed && beingGrabbed)
            {
                GrabInHand(StateMachineManager.instance.leftHand);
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


        public void GrabInHand()
        {
            GrabInHand(StateMachineManager.instance.leftHand);
        }

        private void GrabInHand(HandController hand)
        {
            if (hand.isObjectGrabbed(this)) return;

            handGrabbing = hand;

            OnGrab?.Invoke();

            beingGrabbed = true;

            AudioManager.Instance.PlayAudioSFX(grabAudio);

            if (renderWhenGrabbed)
            {
                for (int i = 0; i < meshRenderer.Length; i++)
                {
                    meshRenderer[i].enabled = true;
                }
            }

            //Set object as child of hand
            transform.SetParent(hand.attachablePoint.transform);

            if (setToPosition)
            {

                if (hand.name == "HandRight")
                {
                    desiredPosition.x *= -1;
                }

                transform.localPosition = Vector3.zero + desiredPosition;
            }

            hand.AddToGrabbedObjects(this);
        }

        public void EndGrabbing()
        {
            beingGrabbed = false;

            if (isSticky) return;
            
            transform.SetParent(previousParent);

            OnRelease?.Invoke();

            handGrabbing.RemoveFromGrabbedObjects(this);

            if (mustReturnToInitial)
            {
                transform.localPosition = initialPosition;
                transform.localRotation = initialRotation;
            }

            if (renderWhenGrabbed)
            {
                if (TryGetComponent<Renderer>(out Renderer render))
                {
                    render.enabled = false;
                }
            }
        }


        public void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Finger"))
            {

                if (fingers.IndexOf(other.GetComponent<Finger>()) < 0)
                {
                    fingers.Add(other.GetComponent<Finger>());
                }

                Panels.instance.SetActive_YouAreTooFar(false);

                if (!onHover)
                {
                    AudioManager.Instance.PlayAudioSFX(hoverAudio);
                    onHover = true;
                }

                HandController hand = other.GetComponent<Finger>().hand;

                // Set Obj to GRABBABLE
                outline.OutlineColor = grabbableColor;
                StopAllCoroutines();

                desiredSize = maxOutlineSize;
                StartCoroutine(OutineAnimation());

                if (!hand.isGrabing)
                {
                    Debug.Log("Grabbable: Hand Not Grabbing");

                    return;
                };

                GrabInHand(hand);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (other.CompareTag("Finger"))
            {
                HandController hand = other.GetComponent<Finger>().hand;

                outline.OutlineColor = grabbableColor;

                if (!hand.isGrabing)
                {
                    Debug.Log("Grabbable: Hand Not Grabbing");
                    return;
                };

                GrabInHand(hand);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Finger")) return;

            fingers.Remove(other.GetComponent<Finger>());

            onHover = fingers.Count != 0;

            // Set Obj to non GRABBABLE
            outline.OutlineColor = outlineColor;

            StopAllCoroutines();

            desiredSize = minOutlineSize;
            StartCoroutine(OutineAnimation());

        }




        IEnumerator OutineAnimation()
        {
            Outline outline = transform.GetComponent<Outline>();

            while (Mathf.Abs(outline.OutlineWidth - desiredSize) > 0.1f)
            {
                outline.OutlineWidth = Mathf.MoveTowards(outline.OutlineWidth, desiredSize, 5 * Time.deltaTime);

                yield return null;
            }
        }

        private void OnDisable()
        {
            Panels.instance.SetActive_YouAreTooFar(false);

            if (onHover)
            {
                AudioManager.Instance.PlayAudioSFX(grabAudio);
            }
        }
    }
}