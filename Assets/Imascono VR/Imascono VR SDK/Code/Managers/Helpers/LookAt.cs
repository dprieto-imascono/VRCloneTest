#if UNITY_EDITOR
using UnityEditor;
#endif

using UnityEngine;

public class LookAtTarget : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Which object should rotate (this if null)")]
    private Transform objectToRotate;

    [SerializeField]
    [Tooltip("Where should look the object to ")]
    private Transform target;

    protected virtual void Update()
    {
        if (target == null) target = Camera.main.transform;
        if (objectToRotate == null) objectToRotate = transform;


        Vector3 dirToTarget = (target.position - objectToRotate.position).normalized;
        objectToRotate.LookAt(objectToRotate.position - dirToTarget, Vector3.up);
    }
}

#if UNITY_EDITOR

[CustomEditor(typeof(LookAtTarget))]
public class LookAtTargetEditor : Editor
{
    public override void OnInspectorGUI()
    {

        // Update the serialized object
        serializedObject.Update();

        LookAtTarget spline = (LookAtTarget)target;

        if (GUILayout.Button("Set Main Camera as Target"))
        {
            // Find the 'target' serialized property
            SerializedProperty targetProperty = serializedObject.FindProperty("target");

            // Set the 'target' property to the main camera's transform
            if (Camera.main != null)
            {
                targetProperty.objectReferenceValue = Camera.main.transform;
            }
            else
            {
                Debug.LogWarning("No Main Camera found in the scene.");
            }
        }

        // Apply any property modifications
        serializedObject.ApplyModifiedProperties();

        // Continue drawing the rest of the inspector
        DrawDefaultInspector();
    }

}

#endif