using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "Module", menuName = "Modules", order = 1)]
public class ModuleScriptableObject : ScriptableObject
{

    [Header("Display Scenes")]
    public bool canDisplayScenes;


    [Header("Module Info")]
    public string ModuleName;
    public int moduleIndex;
    
    [Header("List of scenes")]
    public List<SceneInfo> moduleScenes;

    [Header("Bootstrap Scene")]
    public int bootstrapSceneIndex;

    [Header("End Scene")]
    public SceneInfo endScene;

    [Header("Start Panel Text")]
    public string titleTextModuleSelector;
    public string subtitleTextModuleSelector;
    public string usCodeModuleSelector;
    public string broughtToYouTextModuleSelector;

}

[Serializable]
public class SceneInfo
{
    public string name;

    public Sprite sceneImage;

    public int sceneIndex;
    public int storeIndex;

    public Scene Scene
    {
        get
        {
            return SceneManager.GetSceneByBuildIndex(sceneIndex);
        }
    }

    public bool displayInSceneSelector = true;
    public bool autoFadeToEnter = true;

}