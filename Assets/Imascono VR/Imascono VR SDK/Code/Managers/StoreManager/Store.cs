using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace ImasconoVR
{


    [Serializable]
    public class Language
    {
        public string languageName;
        public string languagePath;
    }

    [Serializable]
    public class TextItem
    {
        public string id;
        public string name;
        public string content;

        public TextItem(string id, string name, string content)
        {
            this.id = id;
            this.name = name;
            this.content = content;
        }
    }
    public class Store : MonoBehaviour
    {
        public static Store Instance;

        public event Action OnStoreLoad;

        private Language currentLanguage;

        public List<Language> language;

        [Header("All paths must not start by /")]

        public string audioPath;
        public string textPath;

        Dictionary<string, AudioClip> audioStore = new Dictionary<string, AudioClip>();
        Dictionary<string, TextItem> textStore = new Dictionary<string, TextItem>();

        List<TextItem> textList = new List<TextItem>();
        public int moduleIndex;
        public int currentScene = 0;

        bool overrideNextLoadSceneResources = false;

        [HideInInspector]
        public bool isFullyLoaded;

        public List<TextItem> auxText = new List<TextItem>();

        private void Awake()
        {
            if (Instance != null)
            {
                DestroyImmediate(gameObject);
                return;
            }

            Instance = this;
            ChangeLanguage(0);

        }


        public void SetModule()
        {
            moduleIndex = ModuleManager.Instance.GetModuleIndex();
            currentScene = 0;
        }
        public void SetScene(int sceneIndex)
        {
            List<SceneInfo> scenes = ModuleManager.Instance.GetModuleScenes();
            currentScene = scenes.FindIndex(0, scenes.Count, (scene) =>
            {
                return scene.sceneIndex == sceneIndex;
            });
        }


        private void LoadResources()
        {
            isFullyLoaded = false;

            //Prevent load wrong module || wrong scene at module selection
            string starterPath = currentLanguage.languagePath + "/Module_" + moduleIndex + "/Scene" + currentScene + "/";

            //Set Phrases 
            LoadTextAsset(starterPath + textPath);

            //Load Audio 
            PoblateAudioDictionary(LoadResources(starterPath + audioPath, typeof(AudioClip)).Cast<AudioClip>().ToArray());

            isFullyLoaded = true;
            OnStoreLoad?.Invoke();
        }

        #region Poblate Dictionary

        private void PoblateAudioDictionary(AudioClip[] audios)
        {

            audioStore.Clear();

            foreach (AudioClip audio in audios)
            {
                audioStore[audio.name] = audio;
            }

        }

        #endregion

        #region Loaders

        private System.Object[] LoadResources(string path, Type type)
        {
            return Resources.LoadAll(path, type);
        }

        private void LoadTextAsset(string path)
        {
            TextAsset[] textContent = LoadResources(path, typeof(TextAsset)).Cast<TextAsset>().ToArray();

            if (textContent.Length == 0) return;

            List<Dictionary<string, object>> data = CSVReader.Read(textContent[0].text);

            textStore.Clear();
            textList.Clear();

            for (int i = 0; i < data.Count; i++)
            {

                string id = data[i]["id"].ToString();
                string name = data[i]["name"].ToString();
                string content = data[i]["content"].ToString();

                textStore.Add(id, new TextItem(id, name, content));
                textList.Add(new TextItem(id, name, content));
            }
        }

        #endregion

        #region Public Methods
        public void ChangeLanguage(int index)
        {
            currentLanguage = language[index];

            LoadResources();
        }

        public void LoadSceneResources(int sceneIndex)
        {
            if (!overrideNextLoadSceneResources)
            {
                currentScene = sceneIndex;
            }
            else
            {
                overrideNextLoadSceneResources = false;
            }

            LoadResources();
        }


        public void LoadInitialScene()
        {

            overrideNextLoadSceneResources = true;
            currentScene = 0;

            LoadResources();
        }

        #region Getters

        public string GetText(string id)
        {
            TextItem item;

            if (textStore.TryGetValue(id, out item))
            {
                Debug.Log($"Store has been asked for {id}, the result is {item.content}");
                return item.content;
            }
            else
            {

                Debug.Log($"Store has been asked for {id}, the result is {null}");
                return null;
            }

        }

        public AudioClip GetAudio(string id)
        {

            AudioClip clip;

            audioStore.TryGetValue(id, out clip);

            if (clip == null) Debug.LogError("Store Error: Audio Clip | " + id + " | not found");
            return clip;
        }

        #endregion

        #endregion

    }

    public class CSVReader
    {
        static string SPLIT_RE = @";(?=(?:[^""]*""[^""]*"")*(?![^""]*""))";
        static string LINE_SPLIT_RE = @"\r\n|\n\r|\n|\r";
        static char[] TRIM_CHARS = { '\"' };

        public static List<Dictionary<string, object>> Read(string content)
        {
            List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();

            var lines = Regex.Split(content, LINE_SPLIT_RE);

            if (lines.Length <= 1) return list;

            var header = Regex.Split(lines[0], SPLIT_RE);
            for (var i = 1; i < lines.Length; i++)
            {
                var values = Regex.Split(lines[i], SPLIT_RE);

                if (values.Length == 0 || values[0] == "") continue;

                var entry = new Dictionary<string, object>();
                for (var j = 0; j < header.Length && j < values.Length; j++)
                {
                    string value = values[j];
                    value = value.TrimStart(TRIM_CHARS).TrimEnd(TRIM_CHARS).Replace("\\", "");
                    object finalvalue = value;
                    int n;
                    float f;
                    if (int.TryParse(value, out n))
                    {
                        finalvalue = n;
                    }
                    else if (float.TryParse(value, out f))
                    {
                        finalvalue = f;
                    }
                    Debug.Log(finalvalue);

                    entry[header[j]] = finalvalue;
                }

                list.Add(entry);
            }
            return list;
        }
    }
}