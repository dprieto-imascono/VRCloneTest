using System;
using UnityEngine;
using UnityEngine.Events;

namespace ImasconoVR
{
    [AddComponentMenu("")]// This hides the component from the "Add Component" menu
    [RequireComponent(typeof(Rigidbody))]
    public class ButtonInteractionParent : MonoBehaviour
    {
        #region Public Variables

        public bool launchOnClick = false;

        public bool displayEndRay = true;
        public bool canBeClickedMultipleTimes;
        
        [Space]

        ///Scale Options
        public bool scaleOnHover;
        public float scaleAnimationSpeed = 0.3f;
        public Vector2 size = new Vector2(1, 1.2f);

        ///Events
        [Serializable]
        public class ButtonClickedEvent : UnityEvent { }

        public ButtonClickedEvent OnClick;
        [Space]
        public ButtonClickedEvent OnHoverDelegate;
        [Space]
        public ButtonClickedEvent OnExit;
        [Space]
        public ButtonClickedEvent OnUpdate;

        #endregion


        #region Private Variables

        protected bool clicked = false;
        protected bool onHover = false;


        protected AudioClip tapAudio;
        protected AudioClip hoverAudio;

        #endregion

        #region Private Methods


        /// <summary> Load audios From Resources </summary>
        private void Awake()
        {
            if (tapAudio == null)
            {
                tapAudio = Resources.Load<AudioClip>("SFX/tap");
            }
            if (hoverAudio == null)
            {
                hoverAudio = Resources.Load<AudioClip>("SFX/hover");
            }

            gameObject.layer = LayerMask.NameToLayer("Pinchable");
        }

        /// <summary>
        /// Set initial config for shared resources
        /// </summary>
        protected void ParentStart()
        {
            //Initial settings
            Rigidbody rb = GetComponent<Rigidbody>();
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        #endregion

        /// <summary>
        /// Calls OnUpdate, and calls for hover lerp
        /// </summary>
        protected void ParentUpdate()
        {
            OnUpdate?.Invoke();


            if (scaleOnHover)
            {
                float scale = Mathf.Lerp(transform.localScale.x, (onHover ? size.y : size.x), Time.deltaTime);
                transform.localScale = new Vector3(scale, scale, scale);
            }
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
                AudioManager.Instance?.PlayAudioSFX(tapAudio);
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
                OnClick.Invoke();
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
            }
        }

        /// <summary>
        /// On Exit via ray
        /// </summary>
        public virtual void OnExitButton() { }

        /// <summary>
        /// On Hover via ray
        /// </summary>
        public virtual void OnHover() { }

        /// <summary>
        /// On Click via ray
        /// </summary>
        public virtual void Click() { }

    }
}