#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Unity.VisualScripting;
using System;

[CustomEditor(typeof(ImasconoVR.Grabbable))]

public class GrabbableEditor : Editor
{
    Color clickedColor = new Color32(0x38, 0x38, 0x38, 0xFF);

    bool SettingsAmpliados = false;
    bool EventsAmpliados = true;

    Vector3 lastPostion;


    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        ImasconoVR.Grabbable grab = (ImasconoVR.Grabbable)target;

        GUILayout.Space(10);
        if (GUILayout.Button(grab.beingGrabbed ? "Release Object" : "Grab Object", GUILayout.Height(50)))
        {
            if (grab.beingGrabbed)
            {
                grab.EndGrabbing();

            }
            else
            {
                grab.GrabInHand();

            }
        }

        GUILayout.Space(10);

        //Use Gravity
        SettingsAmpliados = EditorGUILayout.Foldout(SettingsAmpliados, "Settings");

        if (SettingsAmpliados)
        {


            //Use Sticky
            CreateLabelText("Is Sticky");
            CreateToolTip("If check, once grabbed the gameobject will never get off the hand");
            CreateButton(ref grab.isSticky, () =>
            {
                grab.hasGravity = false;

            }, null, "Is Sticky", "Not Sticky");

            CreateLabelText("Set To Position");
            CreateToolTip("If check, once grabbed the gameobject will be set to the position of the object set in the field Position To Set");
            CreateButton(ref grab.setToPosition, () =>
            {
                grab.setToPosition = false;

            }, null, "Will be set to position", "Will not be set to position");

            if (grab.setToPosition)
            {
                GUILayout.Space(10);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("positionToSet")); //Display the property
            }
        }
        GUILayout.Space(10);

        EventsAmpliados = EditorGUILayout.Foldout(EventsAmpliados, "Events");

        if (EventsAmpliados)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("OnGrab")); //Display the property
            EditorGUILayout.PropertyField(serializedObject.FindProperty("OnUpdate")); //Display the property
            EditorGUILayout.PropertyField(serializedObject.FindProperty("OnRelease")); //Display the property
        }


        if (GUILayout.Button(grab.freeGrab ? "Poses Driven Grab" : "Free Grab", GUILayout.Height(35)))
        {
            grab.freeGrab = !grab.freeGrab;
        }

        if (grab.freeGrab)
            EditorGUILayout.PropertyField(serializedObject.FindProperty("handPoses"));


        serializedObject.ApplyModifiedProperties();
        GUILayout.Space(10);

        // Apply changes to the serialized object
        if (GUI.changed || lastPostion != grab.transform.position)
        {
            lastPostion = grab.transform.position;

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

#endif