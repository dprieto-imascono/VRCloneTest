#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System;

namespace ImasconoVR
{
    [CustomEditor(typeof(HandController))]

    public class HandControllerEditor : Editor
    {
        Color clickedColor = new Color32(0x38, 0x38, 0x38, 0xFF);

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            HandController hc = (HandController)target;

            DrawDefaultInspector();

            // Apply changes to the serialized object
            if (GUI.changed)
            {
                EditorUtility.SetDirty(target);
            }
        }

        public void CreateButton(ref bool state, Action onClikedTrue, Action onClikedFalse, string buttonTextClicked, string buttonText)
        {
            Rect buttonRect = EditorGUILayout.GetControlRect();
            buttonRect.height = 20;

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