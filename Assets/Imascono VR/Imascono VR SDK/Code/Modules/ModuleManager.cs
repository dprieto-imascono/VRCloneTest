using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ImasconoVR
{

    public class ModuleManager : MonoBehaviour
    {
        public static ModuleManager Instance;

        public List<ModuleScriptableObject> modules = new List<ModuleScriptableObject>();

        [Header("References")]
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI subtitleText;
        public TextMeshProUGUI broughtBytitleText;
        public TextMeshProUGUI usTitleText;

        public int moduleSelected;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                DestroyImmediate(gameObject);
            }
        }

        void Start()
        {
            moduleSelected = -1;
        }

        public void SelectModuleIndex(int moduleIndex)
        {
            moduleSelected = moduleIndex;

            titleText.text = modules[moduleSelected].titleTextModuleSelector;
            subtitleText.text = modules[moduleSelected].subtitleTextModuleSelector;
            broughtBytitleText.text = modules[moduleSelected].broughtToYouTextModuleSelector;
            usTitleText.text = modules[moduleSelected].usCodeModuleSelector;

            StateMachineManager.instance.SetDisplayRay(false);
        }

        public ModuleScriptableObject GetModule() => modules[moduleSelected];
        public int GetModuleIndex() => modules[moduleSelected].moduleIndex;

        public int GetLastScene() => modules[moduleSelected].endScene.sceneIndex;
        public int GetBootstrapSceneIndex() => modules[moduleSelected].bootstrapSceneIndex;

        public List<SceneInfo> GetModuleScenes()
        {
            if (moduleSelected < 0)
                return null;

            return modules[moduleSelected].moduleScenes;
        }
    }
}