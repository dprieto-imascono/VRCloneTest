using System;
using System.Collections.Generic;
using Oculus.Platform.Models;
using UnityEngine;

namespace ImasconoVR
{
    [Serializable]
    public struct Distances {
        [Header("Pinch")]
        [SerializeField]
        [Range(0, 0.1f)]
        public float distanceToStartPinch;
        [SerializeField]
        [Range(0, 0.1f)]
        public float distanceToPinch;
        [Header("Grab")]
        [SerializeField]
        [Range(0, 0.1f)]
        public float distanceToGrab_Fingers;
        [SerializeField]
        [Range(0, 0.1f)]
        public float distanceToGrab_Thumb;
        [Space]
        [SerializeField]
        [Range(0, 0.1f)]
        public float distanceToReleaseGrab_Fingers;
        [SerializeField]
        [Range(0, 0.1f)]
        public float distanceToReleaseGrab_Thumb;
    }

    public class HandController : MonoBehaviour
    {
        public new string name;

        public bool canDisplayRay;

        private GameObject thumbCollider,indexCollider, middleCollider, palmCollider;

      [HideInInspector]
        public GameObject attachablePoint;

        [Header("Ray")]
        [SerializeField]
        private GameObject endRayIndicator;
        [SerializeField]
        private GameObject rayStartPosition;
        [SerializeField]
        private GameObject rayModel;
        private SkinnedMeshRenderer rayModel_Mesh;
        [SerializeField]
        private float maxDistance;


        [Header("Settings")]
        [SerializeField]
        Distances distances;
        

        [HideInInspector]
        public bool isPitching = false;
        [HideInInspector]
        public bool isGrabing = false;
        [HideInInspector]
        public bool isStartingToPinch = false;


        private List<Grabbable> grabbedObjects = new List<Grabbable>();


        [Space]
        public GameObject visualModel;

        ButtonInteractionParent lastButton;

        bool canPinchAgain = true;

        Color initialInnerColorHands;
        Color initialOutterColorHands;

        Transform rayScaleObject;
        Material rayMeshMaterial;
        Vector2 deltaMesh; //x is when 0, y when 100
        Color rayColorHelper;


        [Header("Debug")]
        public bool debugGrab;
        Vector3 positionIndex;
        Vector3 positionMiddle;
        Vector3 positionThumb;

        private void Awake() {

            try{
                GetReferencesMeta();
                
                if (indexCollider == null || middleCollider == null || palmCollider == null) {
                    Debug.LogError("No se han encontrado los colliders de la mano, se intentará con los de Pico");
                }            
            }
            catch (Exception e){
                Debug.Log(e.Message);
                GetReferencesPico();
            }
        }

        public void GetReferencesPico()
        {
            indexCollider = transform.GetChild(0).GetChild(1).GetChild(0).GetComponentInChildren<Finger>().gameObject;
            middleCollider = transform.GetChild(0).GetChild(1).GetChild(2).GetComponentInChildren<Finger>().gameObject;
            palmCollider = transform.GetChild(0).GetChild(1).GetChild(3).GetComponentInChildren<Finger>().gameObject;
            thumbCollider = transform.GetChild(0).GetChild(1).GetChild(5).GetComponentInChildren<Finger>().gameObject;

            attachablePoint = transform.GetChild(0).GetChild(1).GetChild(3).GetChild(1).gameObject;
        }

        public void GetReferencesMeta()
        {
            indexCollider = transform.GetChild(0).GetChild(2).GetChild(0).GetChild(0).GetChild(2).GetChild(0).gameObject;
            middleCollider = transform.GetChild(0).GetChild(3).GetChild(0).GetChild(0).GetChild(2).GetChild(0).gameObject;
            palmCollider = transform.GetChild(0).GetChild(0).GetChild(1).gameObject;
            thumbCollider = transform.GetChild(0).GetChild(6).GetComponentInChildren<Finger>().gameObject;

            attachablePoint = transform.GetChild(0).GetChild(2).GetChild(0).gameObject;
        }


        private void Start()
        {

#if UNITY_EDITOR
            positionIndex = indexCollider.transform.localPosition;
            positionMiddle = middleCollider.transform.localPosition;
            positionThumb = thumbCollider.transform.localPosition;
#endif

            Material mat = visualModel.GetComponent<SkinnedMeshRenderer>().material;

            rayModel_Mesh = rayModel.GetComponent<SkinnedMeshRenderer>();
            rayScaleObject = rayModel.transform.GetChild(0).GetComponent<Transform>();
            rayMeshMaterial = rayScaleObject.transform.GetChild(0).GetComponent<MeshRenderer>().material;
            rayColorHelper = rayMeshMaterial.color;

            Transform initialPosition = rayModel.transform.GetChild(1);
            Transform finalPosition = rayModel.transform.GetChild(2);

            deltaMesh = new Vector2(initialPosition.localPosition.y, finalPosition.localPosition.y);
        }

        #region Update buttons

        void Update()
        {
            #if UNITY_EDITOR

            if (debugGrab)
            {
                indexCollider.transform.position = palmCollider.transform.position;
                middleCollider.transform.position = palmCollider.transform.position;
                thumbCollider.transform.position = palmCollider.transform.position;
            }
            else
            {
                indexCollider.transform.localPosition = positionIndex;
                middleCollider.transform.localPosition = positionMiddle;
                thumbCollider.transform.localPosition = positionThumb;
            }
            
            #endif

            CheckDistances();

            if (isStartingToPinch)
            {
                RaycastHit hit;
                LayerMask mask = LayerMask.GetMask(new string[]{"AlwaysVisible","AlwaysVisibleUI", "Default"});


                if (Physics.Raycast(rayStartPosition.transform.position, rayStartPosition.transform.forward, out hit, Mathf.Infinity, ~mask))
                {
                    ButtonInteractionParent button = hit.collider.GetComponent<ButtonInteractionParent>();
                    
                    //Control Button state
                    HandleButtonHover(button);

                    //Control End Ray Indicator 
                    UpdateRayIndicator(hit.point, button);

                    if (isPitching)
                    {
                        //Control Click state
                        HandleButtonClick(button);
                    }
                    else
                    {
                        canPinchAgain = true;
                    }

                    lastButton = button;
                }
                else
                {
                    // Reset button when no button is clicked
                    ResetLastButton();
                    endRayIndicator.SetActive(false);
                }
            }
            else
            {
                ResetLastButton();
                canPinchAgain = true;
                endRayIndicator.SetActive(false);
            }
        }

        /// <summary> Calls for different events on the buttons
        /// </summary>
        /// <param name="button">The new Button</param>
        void HandleButtonHover(ButtonInteractionParent button)
        {
            if (button != null && lastButton != null)
            {
                if (button == lastButton)
                {
                    button.OnHover();
                }
                else
                {
                    lastButton.OnExitButton();
                    button.OnHover();
                }
            }
            else if (button == null && lastButton != null)
            {
                lastButton.OnExitButton();
            }
        }

        /// <summary> Controls the End Ray Indicator depending on the button
        /// </summary>
        /// <param name="endRayPosition">The position for the end ray</param>
        /// <param name="button">The button to control</param>
        void UpdateRayIndicator(Vector3 endRayPosition, ButtonInteractionParent button)
        {
            if (canDisplayRay && (button == null || (button != null && button.displayEndRay)))
            {
                endRayIndicator.SetActive(true);
                endRayIndicator.transform.position = endRayPosition;
            }
            else
            {
                endRayIndicator.SetActive(false);
            }
        }

        /// <summary> Control if the button gets clicked or not
        /// </summary>
        /// <param name="button">Button to be controled</param>
        void HandleButtonClick(ButtonInteractionParent button)
        {
            if (canPinchAgain 
            && (button == null || (button != null && button.displayEndRay)))
            {
                button?.Click();
                canPinchAgain = false;
            }
        }

        /// <summary> Reset button on exit 
        /// </summary>
        void ResetLastButton()
        {
            if (lastButton != null)
            {
                lastButton.OnExitButton();
                lastButton = null;
            }
        }

        #endregion

        public void ChangeColorOfHand(Color baseColor, Color outerColor)
        {
            visualModel.GetComponent<SkinnedMeshRenderer>().material.SetColor("_InnerColor", baseColor);
            visualModel.GetComponent<SkinnedMeshRenderer>().material.SetColor("_OutColor", outerColor);
        }

        public void ResetChangeColorOfHand()
        {
            ChangeColorOfHand(initialInnerColorHands, initialOutterColorHands);
        }

        public void AddToGrabbedObjects(ImasconoVR.Grabbable newObject)
        {
            grabbedObjects.Add(newObject);
        }

        public void RemoveFromGrabbedObjects(ImasconoVR.Grabbable newObject)
        {
            if(!isObjectGrabbed(newObject)) return;
            
            grabbedObjects.Remove(newObject);
        }

        public bool isObjectGrabbed(ImasconoVR.Grabbable obj)
        {
            return grabbedObjects.IndexOf(obj) >= 0;
        }

        private void EndGrab()
        {
            List<ImasconoVR.Grabbable> stickyObj = new List<ImasconoVR.Grabbable>();

            foreach (ImasconoVR.Grabbable g in grabbedObjects)
            {
                if (g.isSticky)
                {
                    stickyObj.Add(g);
                    continue;
                }

                g.EndGrabbing();

            }

            grabbedObjects = stickyObj;
        }

        private void CheckDistances()
        {
            //Pinch
            if (!isGrabing && canDisplayRay)
            {
                float distanceBetweenFingers = Mathf.Min(
                    Vector3.Distance(thumbCollider.transform.position, indexCollider.transform.position),   //Gente Normal
                    Vector3.Distance(thumbCollider.transform.position, middleCollider.transform.position)); //Yaiza

                if (distanceBetweenFingers <= distances.distanceToStartPinch)
                {
                    //Change Color of the fingers to debug Hand
                    thumbCollider.GetComponent<MeshRenderer>().material.color = Color.red;
                    indexCollider.GetComponent<MeshRenderer>().material.color = Color.red;
                    middleCollider.GetComponent<MeshRenderer>().material.color = Color.red;

                    //Change to "IsStartingToPinch"
                    isStartingToPinch = true;


                    //Display RayModel
                    if (!rayModel.activeInHierarchy)
                        rayModel.SetActive(true);


                    if (isStartingToPinch
                    && (Vector3.Distance(thumbCollider.transform.position, indexCollider.transform.position) <= distances.distanceToPinch)
                    || Vector3.Distance(thumbCollider.transform.position, middleCollider.transform.position) <= distances.distanceToPinch)
                    {
                        //Change Color of the fingers to debug Hand
                        thumbCollider.GetComponent<MeshRenderer>().material.color = Color.green;
                        indexCollider.GetComponent<MeshRenderer>().material.color = Color.green;
                        middleCollider.GetComponent<MeshRenderer>().material.color = Color.green;

                        //Change to "IsStartingToPinch" && "IsPitching"
                        isPitching = true;
                    }
                    else
                    {
                        //Not enought near to pinch
                        isPitching = false;
                        canPinchAgain = true;
                    }

                    ///Change Visual Ray
                    //Show Model
                    float meshDelta = (0.07f - distanceBetweenFingers) * (100f / 0.07f);
                    rayModel_Mesh.SetBlendShapeWeight(0, meshDelta);

                    //Modify Ray Alpha
                    float alphaDelta = 100f + meshDelta;
                    rayColorHelper.a = alphaDelta / 255f;
                    rayMeshMaterial.color = rayColorHelper;

                    // Modify scale
                    float scaleDelta = (0.15f - distanceBetweenFingers) * (0.25f / 0.15f);
                    rayScaleObject.localScale = new Vector3(1, 1, scaleDelta);

                    //Modify Position to adapt the model
                    float positionDelta = deltaMesh.x + ((deltaMesh.y - deltaMesh.x) * (meshDelta / 100f));
                    rayScaleObject.localPosition = new Vector3(0, positionDelta, 0);
                }
                else
                {
                    ///No Pinching

                    //Change Color of the fingers to debug Hand
                    thumbCollider.GetComponent<MeshRenderer>().material.color = Color.gray;
                    indexCollider.GetComponent<MeshRenderer>().material.color = Color.gray;
                    middleCollider.GetComponent<MeshRenderer>().material.color = Color.gray;

                    //Change Status
                    isStartingToPinch = false;
                    isPitching = false;

                    //Deactivate ray
                    if (rayModel.activeInHierarchy)
                        rayModel.SetActive(false);
                }
            }
            else
            {
                ///No Pinching

                //Change Status
                isStartingToPinch = false;
                isPitching = false;

                //Deactivate Ray
                rayModel.SetActive(false);
            }


            //Grab
            if (!isGrabing
            && Vector3.Distance(palmCollider.transform.position, indexCollider.transform.position) <= distances.distanceToGrab_Fingers
            && Vector3.Distance(palmCollider.transform.position, middleCollider.transform.position) <= distances.distanceToGrab_Fingers
            && Vector3.Distance(palmCollider.transform.position, thumbCollider.transform.position) <= distances.distanceToGrab_Thumb)
            {
                //Change Color of the fingers to debug Hand
                thumbCollider.GetComponent<MeshRenderer>().material.color = Color.blue;
                indexCollider.GetComponent<MeshRenderer>().material.color = Color.blue;
                middleCollider.GetComponent<MeshRenderer>().material.color = Color.blue;

                //Change Status to grabing
                isGrabing = true;
            }
            else if (isGrabing
            && Vector3.Distance(palmCollider.transform.position, indexCollider.transform.position) > distances.distanceToReleaseGrab_Fingers
            && Vector3.Distance(palmCollider.transform.position, middleCollider.transform.position) > distances.distanceToReleaseGrab_Fingers
            && Vector3.Distance(palmCollider.transform.position, thumbCollider.transform.position) > distances.distanceToReleaseGrab_Thumb)
            {
                //Change Status to not grabing
                isGrabing = false;

                //Deatach all objects from hand
                EndGrab();
            }
        }
    }
}