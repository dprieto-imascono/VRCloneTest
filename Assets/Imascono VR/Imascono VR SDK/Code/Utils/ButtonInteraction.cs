
using System.Collections;
using UnityEngine;

namespace ImasconoVR
{

    [RequireComponent(typeof(Collider))]

    public class ButtonInteraction : ButtonInteractionParent
    {

        #region Public Variable
        public bool useOutline;

        [Space]
        public Color outlineDefaultColor = new Color(42f / 255, 192f / 255, 134f / 255, 255f / 255);
        public Color outlinePinchedColor = new Color(15f / 255, 192f / 255, 134f / 255, 255f / 255);

        [SerializeField]
        [Range(0, 10)]
        float pinchedOutline = 8;

        [SerializeField]
        [Range(0, 10)]
        float defaultOutline = 5;

        #endregion

        #region Private Methods
        Outline outline;

        #endregion

        /// <summary>
        /// Set Initial Configuration
        /// </summary>
        private void Start()
        {
            base.ParentStart();

            GetComponent<Collider>().isTrigger = true;

            //Get Outline + asign width
            if (useOutline)
            {
                outline = GetComponent<Outline>();

                if (outline)
                {
                    outline.OutlineWidth = defaultOutline;
                }
            }
        }

        private void Update() {
            
            base.ParentUpdate();


            #if UNITY_EDITOR

            if (launchOnClick)
            {
                OnClick.Invoke();
                AudioManager.Instance?.PlayAudioSFX(tapAudio);

                launchOnClick = false;
            }
            #endif
        }

        /// <summary>
        /// 
        /// </summary>
        protected void ChangeColorToPinch()
        {
            outline.OutlineColor = outlinePinchedColor;
        }
        /// <summary>
        /// 
        /// </summary>
        protected void ChangeColorToDefault()
        {
            outline.OutlineColor = outlineDefaultColor;
        }

        /// <summary>
        /// Scale the Outline to pinched Size
        /// </summary>
        /// <returns></returns>
        IEnumerator OutlineEffect_PinchIn()
        {
            do
            {
                yield return null;

                outline.OutlineWidth = Mathf.MoveTowards(outline.OutlineWidth, pinchedOutline, Time.deltaTime);

            } while (outline.OutlineWidth < pinchedOutline);
        }

        /// <summary>
        /// Scale the Outline to its default Size
        /// </summary>
        /// <returns></returns>
        IEnumerator OutlineEffect_PinchOut()
        {
            do
            {
                yield return null;

                outline.OutlineWidth = Mathf.MoveTowards(outline.OutlineWidth, defaultOutline, Time.deltaTime);

            } while (outline.OutlineWidth > defaultOutline);
        }

        /// <summary>
        /// Override to base.OnExitButton
        /// </summary>
        public override void OnExitButton()
        {
            if (clicked) return;

            base.onHover = false;

            if (useOutline && outline)
            {

                StopCoroutine(OutlineEffect_PinchIn());
                StartCoroutine(OutlineEffect_PinchOut());

                ChangeColorToDefault();
            }

            OnExit.Invoke();
        }

        /// <summary>
        /// Override to base.OnHover
        /// </summary>
        public override void OnHover()
        {

            if (clicked || onHover) return;

            onHover = true;

            AudioManager.Instance?.PlayAudioSFX(hoverAudio);

            if (useOutline && outline)
            {
                StopCoroutine(OutlineEffect_PinchOut());
                StartCoroutine(OutlineEffect_PinchIn());

                ChangeColorToPinch();
            }

            OnHoverDelegate.Invoke();
        }

        /// <summary>
        /// Override to base.Click
        /// </summary>
        public override void Click()
        {
            //Finger Entering
            OnClick.Invoke();
            AudioManager.Instance?.PlayAudioSFX(tapAudio);

        }

    }
}