using System;
using UnityEngine;
using UnityEngine.Events;

namespace ImasconoVR
{
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(Rigidbody))]
    public class ButtonInteraction : MonoBehaviour
    {

        #region Public Variables

        public bool launchOnClick = false;
        public bool displayEndRay = true;
        public bool canBeClickedMultipleTimes;

        ///Events
        [Serializable]
        public class ButtonClickedEvent : UnityEvent { }

        public ButtonClickedEvent OnClick;
        [Space]
        public ButtonClickedEvent OnHover;
        [Space]
        public ButtonClickedEvent OnExit;
        [Space]
        public ButtonClickedEvent OnUpdate;

        #endregion


        #region Private Variables

        protected bool clicked = false;
        protected bool onHover = false;


        private void Awake()
        {
            gameObject.layer = LayerMask.NameToLayer("Pinchable");
            GetComponent<Collider>().isTrigger = true;

            Rigidbody rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        private void Update()
        {

            OnUpdate?.Invoke();

#if UNITY_EDITOR

            if (launchOnClick)
            {
                OnClick.Invoke();

                launchOnClick = false;
            }
#endif
        }

        /// <summary>
        /// Callback for when finger exits the button
        /// </summary>
        /// <param name="other">The collider entering this object</param>
        protected void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Finger"))
            {
                //Finger Entering
                OnClick.Invoke();
            }
        }


        /// <summary>
        ///Callback for when finger stays in button
        /// </summary>
        /// <param name="other">The collider entering this object</param>
        private void OnTriggerStay(Collider other)
        {
            if (!canBeClickedMultipleTimes) return;

            if (other.CompareTag("Finger"))
            {
                onHover = true;

                OnHover.Invoke();
            }
        }


        /// <summary>
        ///Callback for when finger exits the button
        /// </summary>
        /// <param name="other">The collider entering this object</param>
        protected void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Finger"))
            {
                //Finger Exit
                OnExit.Invoke();
                onHover = false;
            }
        }

        #endregion

    }
}