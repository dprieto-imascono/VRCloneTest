
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace ImasconoVR
{

    [RequireComponent(typeof(BoxCollider))]

    public class ButtonInteractionUI : ButtonInteractionParent
    {

        #region Public Variables

        /// Sprites
        [Space]
        [Header("Change Image on change state?")]
        public bool changeSprite = true;
        [Tooltip("If null it will get the renderer of the object")]
        public Image imageRenderer;

        [SerializeField]
        float secondsUntilDefault = 0.1f;

        [Header("SpritesPath")]
        [SerializeField]
        [Tooltip("Where the images will be load from")]
        string defaultSpritePath;
        [SerializeField]
        [Tooltip("Where the images will be load from")]
        string hoverSpritePath;
        [SerializeField]
        [Tooltip("Where the images will be load from")]
        string clickedSpritePath;


        public bool enablePanelForHover = true;
        public Image hoverImageRenderer;
        public float secsToDisableHovePanel;

        #endregion

        #region Private Variables

        Sprite defaultSprite;
        Sprite hoverSprite;
        Sprite clickedSprite;

        #endregion


        #region Private Methods

        /// <summary>
        /// Get Image Renderer and Sprites
        /// </summary>
        private void Start()
        {
            base.ParentStart();

            //Get renderer from the object
            if (!imageRenderer)
                imageRenderer = GetComponent<Image>();


            //Loads sprites from resources
            defaultSprite = Resources.Load<Sprite>(defaultSpritePath);
            hoverSprite = Resources.Load<Sprite>(hoverSpritePath);
            clickedSprite = Resources.Load<Sprite>(clickedSpritePath);
        }

        private void Update() {
            
            base.ParentUpdate();


            #if UNITY_EDITOR

            if (launchOnClick)
            {
                if (changeSprite && imageRenderer && defaultSprite && hoverSprite && clickedSprite)
                {
                    //We have an image Renderer 
                    StartCoroutine(ChangeToDefaultSprite());
                }
                else if (enablePanelForHover)
                {
                    StartCoroutine(EnableHoverPanel(secsToDisableHovePanel));
                }

                OnClick.Invoke();
                AudioManager.Instance?.PlayAudioSFX(tapAudio);

                launchOnClick = false;
            }
            #endif
        }


        /// <summary>
        /// Changes the Sprites to clicked Sprite, after {secondsUntilDefault} the sprite will change to defaultSprite
        /// </summary>
        IEnumerator ChangeToDefaultSprite()
        {
            base.clicked = true;

            imageRenderer.sprite = clickedSprite;
            yield return new WaitForSeconds(secondsUntilDefault);

            imageRenderer.sprite = defaultSprite;

            OnClick.Invoke();
            AudioManager.Instance?.PlayAudioSFX(base.tapAudio);

            base.clicked = false;
        }

        private new void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Finger"))
            {
                if (changeSprite && imageRenderer && defaultSprite && hoverSprite && clickedSprite)
                {
                    //We have an image Renderer 
                    StartCoroutine(ChangeToDefaultSprite());
                }
                else
                {
                    //Finger Entering
                    OnClick.Invoke();
                    AudioManager.Instance?.PlayAudioSFX(tapAudio);
                }
            }
        }

        private new void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Finger"))
            {
                if (changeSprite && imageRenderer && defaultSprite && hoverSprite && clickedSprite)
                {
                    //We have an image Renderer 
                    OnExitButton();
                }
                else
                {
                    //Finger Exit
                    OnExit.Invoke();
                }
            }
        }


        public override void OnExitButton()
        {
            if (clicked) return;

            base.onHover = false;

            if (changeSprite && imageRenderer && defaultSprite && hoverSprite && clickedSprite)
            {
                imageRenderer.sprite = defaultSprite;
            }

            OnExit.Invoke();
        }

        public override void OnHover()
        {
            if (clicked || onHover) return;

            onHover = true;

            AudioManager.Instance?.PlayAudioSFX(hoverAudio);

            if (changeSprite && imageRenderer && defaultSprite && hoverSprite && clickedSprite)
            {
                imageRenderer.sprite = hoverSprite;
            }

            OnHoverDelegate.Invoke();
        }

        public override void Click()
        {
            if (changeSprite && imageRenderer && defaultSprite && hoverSprite && clickedSprite)
            {
                //We have an image Renderer 
                StartCoroutine(ChangeToDefaultSprite());
            }
            else if (enablePanelForHover)
            {
                StartCoroutine(EnableHoverPanel(secsToDisableHovePanel));
            }
            
            //Finger Entering
            OnClick.Invoke();
            AudioManager.Instance?.PlayAudioSFX(tapAudio);
            
        }

        private IEnumerator EnableHoverPanel(float secs)
        {
            hoverImageRenderer.gameObject.SetActive(true);
            yield return new WaitForSeconds(secs);
            hoverImageRenderer.gameObject.SetActive(false);
        }

        #endregion
    }
}