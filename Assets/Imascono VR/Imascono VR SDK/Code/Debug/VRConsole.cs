using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ImasconoVR
{
    public class VRConsole : MonoBehaviour
    {

        public static VRConsole Instance;


        Dictionary<string, string> debugLogs = new Dictionary<string, string>();
        public TextMeshProUGUI display;

        private void Awake()
        {
#if !DEVELOPMENT_BUILD && !UNITY_EDITOR

        DestroyImmediate(this.transform.parent.gameObject);

#endif

            if (Instance != null)
            {
                DestroyImmediate(this);
                return;
            }

            Instance = this;
        }

        private void OnEnable()
        {
            Application.logMessageReceived += HandleLog;
        }

        private void OnDisable()
        {
            Application.logMessageReceived -= HandleLog;
        }

        void HandleLog(string logString, string stackTrace, LogType type)
        {
            if (type == LogType.Log || type == LogType.Error || type == LogType.Warning)
            {
                string[] splitString = logString.Split(char.Parse(":"));
                string debugKey = splitString[0];
                string debugValue = splitString.Length > 1 ? splitString[1] : "";

                if (debugLogs.ContainsKey(debugKey))
                    debugLogs[debugKey] = debugValue;
                else
                    debugLogs.Add(debugKey, debugValue);
            }

            string displayText = "";
            foreach (KeyValuePair<string, string> log in debugLogs)
            {
                if (log.Value == "")
                    displayText += log.Key + "\n";
                else
                    displayText += log.Key + ": " + log.Value + "\n";
            }

            display.text = displayText;
        }

        public void SkipScene()
        {
            StateMachineManager.instance.states[StateMachineManager.instance.states.Length - 1].OnExit();
        }


        public void NextState()
        {
            StateMachineManager.instance.NextState();

        }

        public void CleanConsole()
        {
            debugLogs.Clear();
            display.text = "";
        }
    }
}