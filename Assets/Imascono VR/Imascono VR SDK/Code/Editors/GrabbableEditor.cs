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


        GUILayout.Space(5);
        CreateLabelText("DEBUG");
        if (GUILayout.Button(grab.beingGrabbed ? "Release Object" : "Grab Object", GUILayout.Height(50)))
        {
            if(grab.beingGrabbed)
            {
                grab.EndGrabbing();

            }
            else{
                grab.GrabInHand();

            }
        }

        GUILayout.Space(10);

        // Crear foldout (zona ocultable)
        SettingsAmpliados = EditorGUILayout.Foldout(SettingsAmpliados, "Settings");

        if (SettingsAmpliados)
        {
            //Use Gravity
            CreateLabelText("Use Gravity");
            CreateButton(ref grab.hasGravity, () =>
            {
                grab.isSticky = false;
                grab.mustReturnToInitial = false;

            }, null, "Use Gravity", "Do Not Use Gravity");

            //Use Sticky
            CreateLabelText("Is Sticky");
            CreateToolTip("If check, once grabbed the gameobject will never get off the hand");
            CreateButton(ref grab.isSticky, () =>
            {
                grab.hasGravity = false;
                grab.mustReturnToInitial = false;

            }, null, "Is Sticky", "Not Sticky");

            //Use Sticky
            CreateLabelText("Return To Initial");
            CreateToolTip("When released, the object will return to its initial position");
            CreateButton(ref grab.mustReturnToInitial, () =>
            {
                grab.hasGravity = false;
                grab.isSticky = false;

            }, null, "Will Return To Initial", "Will Not Return To Initial");

            //Use Sticky
            CreateLabelText("Render When Grabbed");
            CreateToolTip("The renderers will be enabled when the object is grabbed");
            CreateButton(ref grab.renderWhenGrabbed, null, null, "Will Render When Grabbed", "Will Not Render when Grabbed");
            if (grab.renderWhenGrabbed)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("meshRenderer")); //Display the property

                serializedObject.ApplyModifiedProperties(); //update and store the changes
            }

            //Use Set Position
            CreateLabelText("Set Position");
            CreateToolTip("The position relative to the hand");
            CreateButton(ref grab.setToPosition, null, null, "Will use relative position", "Will not use relative position");
            if (grab.setToPosition)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("desiredPosition")); //Display the property

                serializedObject.ApplyModifiedProperties(); //update and store the changes
            }

            //Use Sticky
            CreateLabelText("Too Far panel");
            CreateToolTip("Determines if the Too Far panel will be displayed and where it will be displayed");
            CreateButton(ref grab.displayTooFarPanel, null, null, "Will Display the too far panel", "Will not display the too far panel");
            if (grab.displayTooFarPanel)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("panelPosition")); //Display the property
                EditorGUILayout.PropertyField(serializedObject.FindProperty("distanceToShowPanel")); //Display the property

                serializedObject.ApplyModifiedProperties(); //update and store the changes
            }

            //Use Sticky
            if (grab.GetComponents<Collider>().Length > 1)
            {
                CreateLabelText("Grabbable Colliders");
                CreateToolTip("As the object has more than one collider, set which is used as trigger and which is used as physics collider");
                EditorGUILayout.PropertyField(serializedObject.FindProperty("colliderTrigger")); //Display the property
                EditorGUILayout.PropertyField(serializedObject.FindProperty("colliderGravity")); //Display the property         


                serializedObject.ApplyModifiedProperties(); //update and store the changes
            }
        }

        GUILayout.Space(10);

        EventsAmpliados = EditorGUILayout.Foldout(EventsAmpliados, "Events");

        if (EventsAmpliados)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("OnGrab")); //Display the property
            EditorGUILayout.PropertyField(serializedObject.FindProperty("OnUpdate")); //Display the property
            EditorGUILayout.PropertyField(serializedObject.FindProperty("OnRelease")); //Display the property

            serializedObject.ApplyModifiedProperties();
        }

        GUILayout.Space(10);

        CreateLabelText("SUM UP ");

        CreateLabelText((grab.hasGravity ? "Will" : "Will not") + " use gravity when release");

        CreateLabelText((grab.isSticky ? "Will" : "Will not") + " keep in the hand when release");

        if (grab.renderWhenGrabbed)
        {
            CreateLabelText($"Render the {grab.meshRenderer.Length} meshes when grabbed");
        }
        if (grab.mustReturnToInitial)
        {
            CreateLabelText($"Return to its position {grab.transform.position} when released");
        }
        if (grab.setToPosition)
        {
            CreateLabelText($"Will be setted on {grab.desiredPosition} when grabbed");
        }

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