#if UNITY_EDITOR
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(HandRecorder))]
public class HandRecorderEditor : Editor
{
    private SerializedProperty targetParent;
    private SerializedProperty toggleRecordingKey;
    private SerializedProperty isRecording;
    private SerializedProperty recordInterval;

    private SerializedProperty clipName;
    private SerializedProperty savePath;
    private SerializedProperty addTimestampToFileName;

    private SerializedProperty detectNewObjects;


    private void OnEnable()
    {
        targetParent = serializedObject.FindProperty("targetParent");
        toggleRecordingKey = serializedObject.FindProperty("toggleRecordingKey");
        isRecording = serializedObject.FindProperty("isRecording");
        recordInterval = serializedObject.FindProperty("recordInterval");

        clipName = serializedObject.FindProperty("clipName");
        savePath = serializedObject.FindProperty("savePath");
        addTimestampToFileName = serializedObject.FindProperty("addTimestampToFileName");

        detectNewObjects = serializedObject.FindProperty("detectNewObjects");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.Space(5);
        EditorGUILayout.LabelField("🎬 Hand Recorder", EditorStyles.largeLabel);
        EditorGUILayout.HelpBox("Graba las transformaciones de una jerarquía de objetos y genera un AnimationClip en tiempo real.", MessageType.Info);

        DrawSection("🎥 Grabación", () =>
        {
            EditorGUILayout.PropertyField(targetParent, new GUIContent("Objeto raíz a grabar", "El objeto padre que contiene todos los objetos que deseas grabar."));


            GUILayout.Space(10);
            GUILayout.Label("🔍 Accesos rápidos", EditorStyles.boldLabel);

            if (GUILayout.Button("👋 Buscar Mano Derecha", GUILayout.Height(20)))
            {
                TrySelectHand(false);
            }

            if (GUILayout.Button("🤚 Buscar Mano Izquierda", GUILayout.Height(20)))
            {
                TrySelectHand(true);
            }

            GUILayout.Space(10);

            EditorGUILayout.PropertyField(toggleRecordingKey, new GUIContent("Tecla de grabación", "Tecla que inicia/detiene la grabación durante el juego."));
            EditorGUILayout.PropertyField(recordInterval, new GUIContent("Intervalo (s)", "Tiempo entre cada frame grabado."));
            EditorGUILayout.PropertyField(detectNewObjects, new GUIContent("Detectar nuevos objetos", "Permite grabar objetos nuevos que aparezcan durante la grabación."));
        });

        DrawSection("💾 Guardado", () =>
        {
            EditorGUILayout.PropertyField(clipName, new GUIContent("Nombre del Clip", "Nombre base del archivo de animación."));
            EditorGUILayout.PropertyField(savePath, new GUIContent("Ruta de guardado", "Ruta relativa dentro de Assets donde se guardarán las animaciones."));
            EditorGUILayout.PropertyField(addTimestampToFileName, new GUIContent("Añadir timestamp", "Agrega fecha y hora al nombre del archivo."));
        });

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Controles");


        GUILayout.Space(10);
        GUILayout.Label("Generar Mano Fantasma", EditorStyles.boldLabel);

        if (GUILayout.Button("➕ Generar Mano Fantasma Izquierda"))
        {
            CreateGhostHand(true);
        }

        if (GUILayout.Button("➕ Generar Mano Fantasma Derecha"))
        {
            CreateGhostHand(false);
        }


        HandRecorder recorder = (HandRecorder)target;
        GUILayout.Space(20);
        if (GUILayout.Button("Guardar mano como Pose", GUILayout.Height(25)))
        {
            recorder.SaveCurrentPoseToNewScriptable("Assets/Resources/NewHandPose.asset");
        }

        GUILayout.Space(20);
        if (GUILayout.Button("📁 Abrir Carpeta de Guardado", GUILayout.Height(35)))
        {
            recorder.OpenSaveFolder();
        }

        GUILayout.Space(10);

        if (Application.isPlaying)
        {
            GUI.enabled = true;

            GUI.backgroundColor = recorder.isRecording ? Color.red : Color.green;
            if (GUILayout.Button(recorder.isRecording ? "⏹ Detener Grabación" : "⏺ Iniciar Grabación", GUILayout.Height(35)))
            {
                if (recorder.isRecording)
                    recorder.StopRecording();
                else
                    recorder.StartRecording();
            }
            GUI.backgroundColor = Color.white;

            GUI.enabled = !recorder.isRecording;
            if (GUILayout.Button("💾 Guardar Animación Ahora", GUILayout.Height(25)))
            {
                recorder.SaveAnimationClip();
            }


            GUI.enabled = true;
        }
        else
        {
            EditorGUILayout.HelpBox("Inicia el juego (Play Mode) para acceder a los controles de grabación.", MessageType.Warning);
        }

        serializedObject.ApplyModifiedProperties();

    }

    private void DrawSection(string title, System.Action drawContent)
    {
        EditorGUILayout.Space(5);
        EditorGUILayout.LabelField(title);
        EditorGUILayout.BeginVertical("box");
        drawContent.Invoke();
        EditorGUILayout.EndVertical();
    }

    private void TrySelectHand(bool leftHand)
    {
        if (HandsManager.instance == null)
        {
            Debug.LogWarning("❌ HandsManager.instance es null. Asegúrate de que existe en la escena.");
            return;
        }

        Transform hand = (leftHand ? HandsManager.instance.leftHand : HandsManager.instance.rightHand)?.transform;

        if (hand == null)
        {
            Debug.LogWarning($"❌ No se encontró la mano {(leftHand ? "izquierda" : "derecha")}. Verifica que HandsManager tenga las referencias asignadas.");
            return;
        }

        HandRecorder recorder = (HandRecorder)target;
        Undo.RecordObject(recorder, "Cambiar targetParent"); // Para que sea deshacer-friendly
        recorder.targetParent = hand;

        EditorUtility.SetDirty(recorder); // Asegura que Unity guarde el cambio
    }

    private void CreateGhostHand(bool isLeft)
    {
        GameObject prefab = isLeft ? HandsManager.instance.handPoseLPrefab : HandsManager.instance.handPoseRPrefab;

        if (prefab == null)
        {
            Debug.LogWarning($"⚠️ No se ha asignado el prefab de la mano {(isLeft ? "izquierda" : "derecha")}.");
            return;
        }

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.name = prefab.name + "_Instance";
        Undo.RegisterCreatedObjectUndo(instance, "Crear Mano Fantasma");

        Debug.Log($"✅ Mano fantasma {(isLeft ? "izquierda" : "derecha")} generada: {instance.name}");
    }


}
#endif