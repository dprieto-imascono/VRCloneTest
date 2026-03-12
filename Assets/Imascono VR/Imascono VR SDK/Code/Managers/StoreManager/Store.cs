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
        public event Action OnChangeLanguage;

        public Language currentLanguage;

        [Header("________")]
        public List<Language> language;

        [Header("All paths must not start by /")]

        public string audioPath;
        public string textPath;


        Dictionary<string, AudioClip> audioStore = new Dictionary<string, AudioClip>();
        Dictionary<string, TextItem> textStore = new Dictionary<string, TextItem>();


        public List<TextItem> auxList;

        [HideInInspector]
        public bool isFullyLoaded;

        private void Awake()
        {
            if (Instance != null)
            {
                DestroyImmediate(gameObject);
                return;
            }

            Instance = this;


            isFullyLoaded = false;
            currentLanguage = language[0];
            LoadResources();
        }


        private void LoadResources()
        {
            isFullyLoaded = false;


            //Set Phrases 
            LoadTextAsset(textPath + "/" + currentLanguage.languagePath + "/");

            //Load Audio 
            PoblateAudioDictionary(LoadResources(currentLanguage.languagePath + "/" + audioPath, typeof(AudioClip)).Cast<AudioClip>().ToArray());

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
            Debug.Log(path);

            TextAsset[] textContent = LoadResources(path, typeof(TextAsset)).Cast<TextAsset>().ToArray();

            Debug.Log(textContent.Length);

            if (textContent.Length == 0) return;

            List<Dictionary<string, object>> data = CSVReader.Read(textContent[0].text);

            textStore.Clear();

            for (int i = 0; i < data.Count; i++)
            {
                Debug.Log(data[i].ToString());

                string id = data[i]["id"].ToString();
                string name = data[i]["name"].ToString();
                string content = data[i]["content"].ToString();

                textStore.Add(id, new TextItem(id, name, content));
                auxList.Add(new TextItem(id, name, content));
            }
        }

        #endregion


        #region Public Methods

        public void ChangeLanguage(string langcode)
        {
            currentLanguage = language.Find(lang => lang.languageName == langcode);
            OnChangeLanguage?.Invoke();
            LoadResources();
        }

        #region Getters

        public string GetText(string id)
        {
            TextItem item;

            if (textStore.TryGetValue(id, out item))
            {
                return item.content;
            }
            else
            {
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
        static string LINE_SPLIT_RE = @"\r\n|\n\r|\n|\r";
        static char[] TRIM_CHARS = { '\"' };

        public static List<Dictionary<string, object>> Read(string content)
        {
            List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();

            var lines = Regex.Split(content, LINE_SPLIT_RE);

            if (lines.Length <= 1) return list;

            var header = SplitCSVLine(lines[0]);
            Debug.Log(lines.Length);


            foreach(var h in header)
            {
                Debug.Log($"Header {h}");
            }

            for (var i = 1; i < lines.Length; i++)
            {

                var values = SplitCSVLine(lines[i]);

                if (values.Length == 0 || string.IsNullOrWhiteSpace(values[0])) continue;

                var entry = new Dictionary<string, object>();
                for (var j = 0; j < header.Length && j < values.Length; j++)
                {
                    string value = values[j].Trim(TRIM_CHARS).Replace("\\", "");
                    object finalValue = ParseValue(value);
                    entry[header[j]] = finalValue;

                    Debug.Log(finalValue);
                }

                list.Add(entry);
            }
            return list;
        }

        private static string[] SplitCSVLine(string line)
        {
            List<string> result = new List<string>();
            bool inQuotes = false;
            string current = "";

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '\"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(current);
                    current = "";
                }
                else
                {
                    current += c;
                }
            }
            result.Add(current); // Agregar el último valor

            return result.ToArray();
        }

        private static object ParseValue(string value)
        {
            if (int.TryParse(value, out int intValue))
                return intValue;
            if (float.TryParse(value, out float floatValue))
                return floatValue;
            return value;
        }
    }
}



