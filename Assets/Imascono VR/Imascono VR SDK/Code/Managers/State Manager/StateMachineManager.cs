using System;
using System.Collections;
using UnityEngine;


namespace ImasconoVR
{

    public class StateMachineManager : MonoBehaviour
    {
        public static StateMachineManager instance;

        public HandController leftHand;
        public HandController rightHand;

        [SerializeField]
        public State[] states;
        private int currentIndex = 0;

        public bool predominantHandIsLeft;

        State currentState;
        bool mustReturnToPosition = false;
        Vector2 returnToPosition;

        [Space]
        public float distanceToReturnPosition = 0.75f;

        public State GetPreviousState() => currentIndex > 0 ? states[currentIndex--] : null;
        public State GetCurrentState() => currentState;
        public int GetCurrentIndexState() => currentIndex;
        public State GetStateByIndex(int index) => states[index];

        private void Awake()
        {
            if (instance != null)
            {
                Debug.Log("Multiple Script, Destroying this");
                DestroyImmediate(gameObject);
                return;
            }

            instance = this;

            leftHand = GameObject.FindGameObjectWithTag("HandLeft").GetComponent<HandController>();
            rightHand = GameObject.FindGameObjectWithTag("HandRight").GetComponent<HandController>();
        }

        // Start is called before the first frame update
        void Start()
        {
            Debug.Log("Start Manager");
            currentState = states[0];
            currentState.OnEnter();
        }

        /// Check if an object is in hands
        public bool CheckInHands(Grabbable obj)
        {
            if (leftHand == null || rightHand == null)
            {
                return false;
            }

            return leftHand.isObjectGrabbed(obj) || rightHand.isObjectGrabbed(obj);
        }

        /// Change the color of the hands
        public void SetHandsColor(Color innerColor, Color outerColor)
        {

            if (!leftHand || !rightHand) return;

            leftHand.ChangeColorOfHand(innerColor, outerColor);
            rightHand.ChangeColorOfHand(innerColor, outerColor);
        }

        //Set color to default
        public void ResetHandsColor()
        {
            leftHand.ResetChangeColorOfHand();
            rightHand.ResetChangeColorOfHand();
        }

        //Update calls
        private void Update()
        {
            currentState.OnUpdate();
        }

        public void NextState()
        {
            if (mustReturnToPosition)
            {
                StartCoroutine(WaitUntilInPosition());
                return;
            }

            currentIndex += 1;

            if (currentIndex >= states.Length)
            {
                Debug.Log("No more States, Change Scene");
                SceneController.Instance.NextScene(true);
            }
            else
            {
                Debug.Log("Change State");
                currentState = states[currentIndex];
                currentState.OnEnter();
            }
        }

        IEnumerator WaitUntilInPosition()
        {
            Camera main = Camera.main;

            do
            {
                yield return new WaitForSeconds(0.5f);

                Vector2 player = new Vector2(main.transform.position.x, main.transform.position.z);

                float distanceToPoint = Vector2.Distance(returnToPosition, player);

                if (distanceToPoint < distanceToReturnPosition)
                {
                    mustReturnToPosition = false;
                    NextState();
                    break;
                }
            }
            while (true);
        }

        public void SetCameraToPosition(Transform desiredPosition, bool adaptHeight, bool changeOrientation)
        {
            Transform xrOrigin = Camera.main.transform.parent.parent;

            if (changeOrientation)
            {
                Vector3 cameraFlatten = Camera.main.transform.forward;
                cameraFlatten.y = 0;

                // Calcula la diferencia entre los vectores .forward
                Vector3 angles = Quaternion.FromToRotation(cameraFlatten.normalized, desiredPosition.forward).eulerAngles;

                // Aplica la diferencia al objeto xrOrigin
                xrOrigin.Rotate(angles, Space.World);

            }

            Vector3 change = desiredPosition.position - Camera.main.transform.position;

            if (!adaptHeight)
            {
                change.y = 0;

            }

            xrOrigin.position += change;

        }

        /// Hands can display Ray 
        public void SetDisplayRay(bool status)
        {
            leftHand.canDisplayRay = status;
            rightHand.canDisplayRay = status;
        }

        //You are too far panel

        public void GrabHelp(float seconds, Grabbable grabbable)
        {
            StartCoroutine(Coroutine_GrabHelp(seconds, grabbable));
        }

        private IEnumerator Coroutine_GrabHelp(float seconds, Grabbable grabbable)
        {
            yield return new WaitForSeconds(seconds);

            Panels.instance.SetActive_YouAreTooFar(true, grabbable.transform.position + grabbable.panelPosition);
        }

        public void EndGrabHelper()
        {
            StopAllCoroutines();
            Panels.instance.SetActive_YouAreTooFar(false);
        }

        // Arm Panel - Control Scene
        public void ArmPanel_NextScene()
        {
            SceneController.Instance.NextScene(true);
        }

        public void ArmPanel_PreviusScene()
        {

        }

        public void ArmPanel_GoToModuleSelection()
        {

        }

        /// Invoke Like function
        public void WaitForSeconds(Action action, float secs)
        {
            StartCoroutine(WaitForSeconds_Coroutine(action, secs));
        }
        private static IEnumerator WaitForSeconds_Coroutine(Action action, float seconds)
        {
            yield return new WaitForSeconds(seconds);

            action();

        }

        public float MapDistanceToBlendShapeWeight(float distance, float maxDistance)
        {
            // Ensure the distance is clamped between 0 and maxDistance
            distance = Mathf.Clamp(distance, 0, maxDistance);

            // Map the distance to a range between 0 and 100
            float weight = Mathf.Lerp(100, 0, distance / maxDistance);

            return weight;
        }
    }
}