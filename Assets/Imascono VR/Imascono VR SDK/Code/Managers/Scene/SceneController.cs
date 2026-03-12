using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ImasconoVR
{
    public class SceneController : MonoBehaviour
    {
        public static SceneController Instance;

        public float minTimeLoadingScreen;

        float startTime;

        [HideInInspector]
        public bool loadingScene = false;

        private void Awake()
        {
            if (Instance != null)
            {
                DestroyImmediate(Instance.gameObject);
            }

            Instance = this;
        }

#if UNITY_EDITOR

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                NextScene();
            }
            else if (Input.GetKeyDown(KeyCode.F5))
            {
                PrepareChangeScene();
                StartCoroutine(LoadSceneAsync(true, SceneManager.GetActiveScene().buildIndex));
            }
        }
#endif

        /// <summary>
        /// Prepare the thread to load the next scene without affecting the performance of the current scene
        /// </summary>
        private void PrepareChangeScene()
        {
            loadingScene = true;

            Application.backgroundLoadingPriority = ThreadPriority.Low;
            startTime = Time.time;
        }

        /// <summary>
        /// Load the provided scene
        /// </summary>
        /// <param name="sceneIndex">Build Index of the scene </param>
        /// <param name="autoFadeToEnter">Will the fade go out when the scene is loaded</param>
        public void LoadScene(int sceneIndex, bool autoFadeToEnter)
        {
            if (loadingScene) return;

            PrepareChangeScene();

            StartCoroutine(LoadSceneAsync(autoFadeToEnter, sceneIndex));
        }

        /// <summary>
        /// Load the next scene in the build settings
        /// </summary>
        /// <param name="autoStart">Auto Start the next scene (Optional)</param>
        public void NextScene(bool autoFadeToEnter = true)
        {
            if (loadingScene) return;

            PrepareChangeScene();

            StartCoroutine(LoadSceneAsync(autoFadeToEnter, SceneManager.GetActiveScene().buildIndex + 1));
        }

        IEnumerator LoadSceneAsync(bool autoFadeToEnter, int nextSceneIndex)
        {
            AsyncOperation newScene = null;

            Action onEndFade = () =>
            {
                newScene = SceneManager.LoadSceneAsync(nextSceneIndex);
                newScene.allowSceneActivation = false;
            };

            if (!Fade.Instance.isCompletelyFaded)
            {
                Fade.Instance.StartFade(onEndFade);
            }
            else
            {
                onEndFade.Invoke();
            }

            // Wait until newScene is assigned and has loaded to at least 90%
            while (newScene == null || newScene.progress < 0.9f)
            {
                yield return null;
            }

            float loadTime = Time.time - startTime;

            if (loadTime < minTimeLoadingScreen)
            {
                yield return new WaitForSeconds(minTimeLoadingScreen - loadTime);
            }

            if (autoFadeToEnter)
            {
                Fade.Instance.EndFade();
            }

            newScene.allowSceneActivation = true;
            loadingScene = false;
        }
    }
}