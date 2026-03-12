#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System;

namespace ImasconoVR
{
    [CustomEditor(typeof(ButtonInteraction), true)]

    public class ButtonInteractionEditor : Editor
    {
        Color clickedColor = new Color32(0x38, 0x38, 0x38, 0xFF);
        bool SettingsOpen = false;
        bool EventsOpen = false;


        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            ButtonInteraction button = (ButtonInteraction)target;

            CreateButton(ref button.launchOnClick, null, null, "Release Click", "Click", 30);

            GUILayout.Space(20);

            SettingsOpen = EditorGUILayout.Foldout(SettingsOpen, "Settings");

            if (SettingsOpen)
            {
                //Use End Ray
                CreateLabelText("DisplayEndRay");
                CreateButton(ref button.displayEndRay, null, null, "Display EndRay", "Do Not Display EndRay");

                //Can Be Holded
                CreateLabelText("Can be Holded");
                CreateToolTip("If user hold the button the update event will be called");
                CreateButton(ref button.canBeClickedMultipleTimes, null, null, "Can be Holded", "Can Not be Holded");

            }

            GUILayout.Space(10);

            EventsOpen = EditorGUILayout.Foldout(EventsOpen, "Events");

            if (EventsOpen)
            {

                EditorGUILayout.PropertyField(serializedObject.FindProperty("OnClick")); //Display the property
                EditorGUILayout.PropertyField(serializedObject.FindProperty("OnHover")); //Display the property
                EditorGUILayout.PropertyField(serializedObject.FindProperty("OnExit")); //Display the property
                EditorGUILayout.PropertyField(serializedObject.FindProperty("OnUpdate")); //Display the property

                serializedObject.ApplyModifiedProperties();

            }

            GUILayout.Space(10);

            // Apply changes to the serialized object
            if (GUI.changed)
            {
                EditorUtility.SetDirty(target);
            }
        }

        public void CreateButton(ref bool state, Action onClikedTrue, Action onClikedFalse, string buttonTextClicked, string buttonText)
        {
            CreateButton(ref state, onClikedTrue, onClikedFalse, buttonTextClicked, buttonText, 20);
        }

        public void CreateButton(ref bool state, Action onClikedTrue, Action onClikedFalse, string buttonTextClicked, string buttonText, int height)
        {
            Rect buttonRect = EditorGUILayout.GetControlRect();
            buttonRect.height = height;
            buttonRect.width /= 1.2f;

            // Change the background color based on the button's state
            Color originalColor = GUI.backgroundColor;
            GUI.backgroundColor = state ? clickedColor : originalColor;

            // Create a GUI.Button in the inspector
            if (GUI.Button(buttonRect, state ? buttonTextClicked : buttonText))
            {
                if (!state)
                    onClikedTrue?.Invoke();
                else
                    onClikedFalse?.Invoke();

                // Toggle the button's state
                state = !state;
            }

            // Reset the GUI background color to the original color
            GUI.backgroundColor = originalColor;
        }

        public void CreateLabelText(string text)
        {
            // Add a header
            EditorGUILayout.LabelField(text, EditorStyles.boldLabel);

        }

        public void CreateToolTip(string text)
        {
            // Add a tooltip or instructions
            EditorGUILayout.HelpBox(text, MessageType.Info);
        }
    }
}

#endif