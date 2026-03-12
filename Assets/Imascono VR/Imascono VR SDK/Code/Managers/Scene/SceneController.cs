using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ImasconoVR
{
    public class SceneController : MonoBehaviour
    {
        public static SceneController Instance;

        public float minTimeLoadingScreen;

        [Header("Scenes")]
        public List<SceneInfo> scenes;
        int currentScene = 0;
        int bootstrapSceneIndex = 0;

        float startTime;

        public bool loadingScene = false;

        public Transform sceneStartParent;

        int endSceneIndex;

        private void Awake()
        {
            if (Instance != null)
            {
                DestroyImmediate(Instance.gameObject);
            }

            Instance = this;

            currentScene = 0;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                NextScene();
            }
            else if (Input.GetKeyDown(KeyCode.W))
            {
                NextScene(false);
            }
            else if (Input.GetKeyDown(KeyCode.F5))
            {
                PrepareChangeScene();
                StartCoroutine(LoadSceneAsync(true, SceneManager.GetActiveScene().buildIndex));
            }
        }

        public void LoadModule()
        {
            currentScene = 0;
            bootstrapSceneIndex = ModuleManager.Instance.GetBootstrapSceneIndex();
            scenes = ModuleManager.Instance.GetModuleScenes();
            endSceneIndex = ModuleManager.Instance.GetLastScene();
            Store.Instance.LoadInitialScene();
        }

        private void PrepareChangeScene()
        {
            if (loadingScene) return;

            loadingScene = true;
            VRConsole.Instance?.CleanConsole();

            Application.backgroundLoadingPriority = ThreadPriority.Low;
            startTime = Time.time;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sceneIndex"></param>
        public void LoadScene(int sceneIndex, bool autoFadeToEnter)
        {
            PrepareChangeScene();

            currentScene = scenes.FindIndex(0, scenes.Count, (scene) =>
            {
                return scene.sceneIndex == sceneIndex;
            });

            StartCoroutine(LoadScenePlusBoostrapAsync(autoFadeToEnter, sceneIndex));
        }

        public void LoadFirstSceneModule()
        {
            PrepareChangeScene();

            StartCoroutine(LoadScenePlusBoostrapAsync(true, scenes[currentScene].sceneIndex, false));
        }

        /// <summary>
        /// Load the next scene with Fade
        /// </summary>
        /// <param name="autoStart">Auto Start the nex</param>
        public void NextScene(bool autoStart = true)
        {
            PrepareChangeScene();

            StartCoroutine(LoadSceneAsync(autoStart, scenes[currentScene].sceneIndex));
        }

        public void LoadModuleSelector()
        {
            //
            PrepareChangeScene();

            //Back To Settings on Tutorial
            Fade.Instance.SetIsLastScene();

            //Load Scene 0
            StartCoroutine(LoadSceneAsync(false, 1));
        }

        IEnumerator LoadSceneAsync(bool autoStart, int nextSceneIndex)
        {
            AsyncOperation newScene = null;

            Action onEndFade = () =>
            {
                newScene = SceneManager.LoadSceneAsync(nextSceneIndex);
                newScene.allowSceneActivation = false;
            };

            if (!Fade.Instance.isCompletelyFaded)
            {
                if (nextSceneIndex == 1) //Module Selector
                {
                    Fade.Instance.StartFade(onEndFade, false);
                }
                else
                {
                    Fade.Instance.StartFade(onEndFade, true, scenes[currentScene].name);
                }
            }
            else
            {
                onEndFade.Invoke();
            }

            Store.Instance.LoadSceneResources(scenes[currentScene].storeIndex);

            // Wait until newScene is assigned
            while (newScene == null || newScene.progress < 0.9f)
            {
                yield return null;
            }

            if (nextSceneIndex != endSceneIndex) //If no panel , we don't want to wait 
            {
                float loadTime = Time.time - startTime;
                if (loadTime < minTimeLoadingScreen)
                {
                    yield return new WaitForSeconds(minTimeLoadingScreen - loadTime);
                }
            }

            if (autoStart)
            {
                Fade.Instance.EndFade();
            }

            newScene.allowSceneActivation = true;
            loadingScene = false;

            currentScene++;
        }

        IEnumerator LoadScenePlusBoostrapAsync(bool autoStart, int nextSceneIndex, bool displayText = true)
        {

            ///Todo: quitar el texto 
            AsyncOperation newScene = null;

            Action onEndFade = () =>
            {
                newScene = SceneManager.LoadSceneAsync(bootstrapSceneIndex, LoadSceneMode.Single);
            };

            if (!Fade.Instance.isCompletelyFaded)
            {
                Fade.Instance.StartFade(onEndFade, false, "");
            }
            else
            {
                onEndFade.Invoke();
            }

            // Wait until newScene is assigned
            while (newScene == null || !newScene.isDone)
            {
                yield return null;
            }

            while (CleanManagers.instance == null || !CleanManagers.instance.ended)
            {
                yield return null;
            }

            while (Fade.Instance == null)
            {
                yield return null;
            }

            yield return Fade.Instance.FadeForBootstrap(displayText, scenes[currentScene].name);

            newScene = SceneManager.LoadSceneAsync(nextSceneIndex);
            newScene.allowSceneActivation = false;

            Store.Instance.LoadSceneResources(scenes[currentScene].storeIndex);

            // Wait until newScene is assigned
            while (newScene == null || newScene.progress < 0.9f)
            {
                yield return null;
            }

            if (autoStart) Fade.Instance.EndFade();

            newScene.allowSceneActivation = true;
            loadingScene = false;

            currentScene++;
        }
    }
}