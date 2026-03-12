#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System;

namespace ImasconoVR
{
    [CustomEditor(typeof(ButtonInteractionParent), true)]

    public class ButtonParentInteractionEditor : Editor
    {
        Color clickedColor = new Color32(0x38, 0x38, 0x38, 0xFF);
        bool SettingsOpen = false;
        bool EventsOpen = false;


        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            ButtonInteractionParent button = (ButtonInteractionParent)target;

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

                //Should Return to initial
                CreateLabelText("Return To Initial");
                CreateToolTip("When released the object will return to its intial position");
                CreateButton(ref button.scaleOnHover, null, null, "Scale on hover", "Will Not scale on hover");
                if (button.scaleOnHover)
                {
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("scaleAnimationSpeed")); //Display the property
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("size")); //Display the property

                    serializedObject.ApplyModifiedProperties(); //update and store the changes
                }

            }

            GUILayout.Space(10);

            EventsOpen = EditorGUILayout.Foldout(EventsOpen, "Events");

            if (EventsOpen)
            {

                EditorGUILayout.PropertyField(serializedObject.FindProperty("OnClick")); //Display the property
                EditorGUILayout.PropertyField(serializedObject.FindProperty("OnHoverDelegate")); //Display the property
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

    [CustomEditor(typeof(ButtonInteractionUI), true)]

    public class ButtonInteractionUIEditor : ButtonParentInteractionEditor
    {

        bool SpriteSettings = false;

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            ButtonInteractionUI button = (ButtonInteractionUI)target;

            SpriteSettings = EditorGUILayout.Foldout(SpriteSettings, "Sprite Settings");

        
            if(SpriteSettings)
            {
                CreateLabelText("Image");

                //Should Return to initial
                CreateButton(ref button.changeSprite, null, null, "Change Sprites", "Not Change Sprites");
                if (button.changeSprite)
                {
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("imageRenderer")); //Display the property
                    GUILayout.Space(10);
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("defaultSpritePath")); //Display the property
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("hoverSpritePath")); //Display the property
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("clickedSpritePath")); //Display the property

                    // Apply changes to the serialized object
                    serializedObject.ApplyModifiedProperties(); //update and store the changes
                }


                CreateToolTip("If enabled the states ");

                CreateLabelText("Extra Panel");
                //Should Return to initial
                CreateButton(ref button.enablePanelForHover, null, null, "Enable Extra Panel", "Not Enable Extra Panel");
                if (button.enablePanelForHover)
                {
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("hoverImageRenderer")); //Display the property
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("secsToDisableHovePanel")); //Display the property


                    // Apply changes to the serialized object
                    serializedObject.ApplyModifiedProperties(); //update and store the changes
                }
            }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(target);
            }
        }
    }

    [CustomEditor(typeof(ButtonInteraction), true)]

    public class ButtonInteractionEditor : ButtonParentInteractionEditor
    {

        bool OutlineOpen = false;


        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            ButtonInteraction button = (ButtonInteraction)target;

            GUILayout.Space(10);

            OutlineOpen = EditorGUILayout.Foldout(OutlineOpen, "Outline Settings");


            if(OutlineOpen)
            {
                CreateLabelText("Outline");
                //Should Return to initial
                CreateButton(ref button.useOutline, null, null, "Use Outline", "Not use an Outline");
                if (button.useOutline)
                {
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("outlineDefaultColor")); //Display the property
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("outlinePinchIngColor")); //Display the property

                    EditorGUILayout.PropertyField(serializedObject.FindProperty("pinchedOutline")); //Display the property
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("defaultOutline")); //Display the property

                    // Apply changes to the serialized object
                    serializedObject.ApplyModifiedProperties(); //update and store the changes
                }
            }

            if (GUI.changed)
            {
                EditorUtility.SetDirty(target);
            }
        }
    }

}

#endif