using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Video;

namespace ImasconoVR
{


    public class Video360Player : MonoBehaviour
    {
        public static Video360Player Instance;

        public LayerMask defaultMask;
        public LayerMask videoMask;

        public Material skyboxMaterial;
        public VideoPlayer player;

        Action onPlayVideo;
        Action onEndVideo;
        Transform desiredOrientation;

        public bool endFadeWhenEnd;
        private bool videoSkipped;

        double videoDuration;
        float endPercent;

        // Start is called before the first frame update
        void Awake()
        {
            if (Instance != null)
            {
                DestroyImmediate(gameObject);

                return;
            }

            Instance = this;

            player = GetComponent<VideoPlayer>();
        }

        public void PrepareVideo(VideoClip video)
        {

            if (video == null) return;
            player.clip = video;
            player.Prepare();

        }

        public void SetVideoClip(
            VideoClip videoClip,
            Transform initialOrientation = null,
            bool displayPanelFade = false,
            string panelFadeText = "",
            Action onEnd = null,
            bool endFadeWhenEnd = true,
            Action onPlay = null,
            float volume = 1,
            RenderTexture rt = null,
            float endPercent = 1
        )
        {
            if (videoClip == null)
            {
                Debug.LogError("No video");
                return;
            };

            videoSkipped = false;
            videoDuration = videoClip.length;
            this.endPercent = endPercent;

            if (rt)
            {
                player.targetTexture = rt;
                skyboxMaterial.SetTexture("_MainTex", rt);
            }

            if (player.clip == null)
            {
                player.clip = videoClip;
            }

            player.SetDirectAudioVolume(0, volume);

            this.endFadeWhenEnd = endFadeWhenEnd;
            onEndVideo = onEnd;
            onPlayVideo = onPlay;

            desiredOrientation = initialOrientation;

            RenderSettings.skybox = skyboxMaterial;

            // Prepare the video
            if (!displayPanelFade)
            {
                player.prepareCompleted += OnVideoPrepared;
            };

            player.Prepare();

            PlayVideo(displayPanelFade, panelFadeText);
        }

        private void OnVideoPrepared(VideoPlayer source)
        {

            // Unregister the event handler to avoid multiple invocations
            player.prepareCompleted -= OnVideoPrepared;
            player.Play();

            StateMachineManager.instance.WaitForSeconds(() =>
            {
                if (videoSkipped)
                {
                    Debug.Log("Skipped Video");
                    return;
                }
                OnEndVideo();


            }, (float)videoDuration * endPercent);

            // Call EndFadeToVideo when the video is fully loaded
            Fade.Instance.EndFadeToVideo(() =>
            {
                onPlayVideo?.Invoke();
                // Set Camera to 360 Video
                Camera.main.clearFlags = CameraClearFlags.Skybox;

            });
        }

        private void PlayVideo(bool displayPanelFade, string panelFadeText)
        {
            Action onMiddeFade = () =>
            {
                if (desiredOrientation)
                {
                    StateMachineManager.instance.SetCameraToPosition(desiredOrientation, false, true);
                }

                if (displayPanelFade)
                {
                    StartCoroutine(DelayedEndFade());
                }
                else
                {
                    Camera.main.cullingMask = videoMask;
                }
            };

            if (displayPanelFade)
            {
                Fade.Instance.StartFade(onMiddeFade, true, panelFadeText);
            }
            else
            {
                Fade.Instance.StartFadeInScene(onMiddeFade);

                if (Fade.Instance.isfading)
                {
                    onMiddeFade.Invoke();
                    return;
                }
            }
        }

        public void SkipVideo()
        {
            videoSkipped = true;
            OnEndVideo();
        }

        public void OnEndVideo()
        {
            Fade.Instance.StartFadeInScene(() =>
            {
                player.Stop();

                player.clip = null;

                if (endFadeWhenEnd)
                {
                    Camera.main.cullingMask = defaultMask;
                    Camera.main.clearFlags = CameraClearFlags.Color;

                    onEndVideo?.Invoke();

                    Fade.Instance.EndFadeInScene();
                }
                else
                {
                    onEndVideo?.Invoke();
                }
            });
        }

        IEnumerator DelayedEndFade()
        {
            yield return new WaitForSeconds(3f);

            Fade.Instance.EndFadeToVideo(() =>
            {
                player.Play();
                StateMachineManager.instance.WaitForSeconds(OnEndVideo, (float)videoDuration * endPercent);

                onPlayVideo?.Invoke();

                //Set Camera to 360 Video

                Camera.main.clearFlags = CameraClearFlags.Skybox;

            });
        }

    }
}