using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using ImasconoVR;


#if UNITY_EDITOR
using UnityEditor;
#endif

using System.IO;

public class HandRecorder : MonoBehaviour
{
    [Header("Recording Settings")]
    public Transform targetParent; // Objeto padre que se grabará
    Transform lastTargetParent ; // Objeto padre que se grabará
    [Tooltip("Tecla que activa/desactiva la grabación")]
    public KeyCode toggleRecordingKey = KeyCode.R; // Por defecto usa la tecla R
    public bool isRecording = false;
    public float recordInterval = 0.1f; // Time between each keyframe

    [Header("Save Settings")]
    [Tooltip("Nombre del archivo de animación (sin extensión)")]
    public string clipName = "RecordedAnimation";
    [Tooltip("Ruta donde se guardarán las animaciones (relativa a Assets/)")]
    public string savePath = "Animations";
    [Tooltip("Si está activado, añadirá la fecha y hora al nombre del archivo")]
    public bool addTimestampToFileName = true;

    [Header("Recording Options")]
    [Tooltip("Si está activado, detectará nuevos objetos durante la grabación")]
    public bool detectNewObjects = true;

    private float nextRecordTime;
    private AnimationClip animationClip;
    private List<Transform> recordedTransforms = new List<Transform>();
    private Dictionary<Transform, string> transformPaths = new Dictionary<Transform, string>();
    private float lastCheckTime;
    private float checkNewObjectsInterval = 0.5f;
    private string lastSavedPath; // Para guardar la última ruta usada

    private Dictionary<Transform, Dictionary<string, AnimationCurve>> animationCurves = new Dictionary<Transform, Dictionary<string, AnimationCurve>>();

    private float recordingStartTime; // Tiempo cuando comenzó la grabación
    private float recordingTime; // Tiempo relativo de la grabación

    private void InitializeRecording()
    {
        recordedTransforms.Clear();
        transformPaths.Clear();
        animationCurves.Clear();

        // Get all child transforms including the parent
        Transform[] allTransforms = targetParent.GetChild(0).GetComponentsInChildren<Transform>(true);
        recordedTransforms.AddRange(allTransforms);

        // Store the path to each transform relative to the parent
        foreach (Transform t in recordedTransforms)
        {
            string path = GetRelativePath(targetParent, t);
            transformPaths[t] = path;

            // Inicializar las curvas de animación para este transform
            animationCurves[t] = new Dictionary<string, AnimationCurve>
            {
                { "localPosition.x", new AnimationCurve() },
                { "localPosition.y", new AnimationCurve() },
                { "localPosition.z", new AnimationCurve() },
                { "localRotation.x", new AnimationCurve() },
                { "localRotation.y", new AnimationCurve() },
                { "localRotation.z", new AnimationCurve() },
                { "localRotation.w", new AnimationCurve() },
                { "localScale.x", new AnimationCurve() },
                { "localScale.y", new AnimationCurve() },
                { "localScale.z", new AnimationCurve() }
            };
        }

        Debug.Log($"Inicializado grabador con {recordedTransforms.Count} objetos");
    }

    private void Update()
    {
        if (targetParent != null && lastTargetParent != targetParent)
        {
            lastTargetParent = targetParent;
            InitializeRecording();
        }
        
        // Manejar la tecla de grabación
        if (Input.GetKeyDown(toggleRecordingKey))
        {
            if (!isRecording)
            {
                StartRecording();
                RecordFrame();
                Debug.Log("Iniciando grabación...");
            }
            else
            {
                StopRecording();
                Debug.Log("Deteniendo grabación...");
            }
        }

        if (isRecording)
        {
            // Actualizar el tiempo de grabación
            recordingTime = Time.time - recordingStartTime;

            // Verificar nuevos objetos periódicamente
            if (detectNewObjects && Time.time >= lastCheckTime + checkNewObjectsInterval)
            {
                CheckForNewObjects();
                lastCheckTime = Time.time;
            }

            // Grabar frame si es el momento
            if (recordingTime >= nextRecordTime)
            {
                RecordFrame();
                nextRecordTime = recordingTime + recordInterval;
            }
        }
    }

    private void CheckForNewObjects()
    {
        if (targetParent == null) return;

        Transform[] currentTransforms = targetParent.GetChild(0).GetComponentsInChildren<Transform>();

        bool foundNewObjects = false;

        foreach (Transform t in currentTransforms)
        {
            if (!recordedTransforms.Contains(t))
            {
                recordedTransforms.Add(t);
                string path = GetRelativePath(targetParent, t);
                transformPaths[t] = path;

                // Inicializar las curvas de animación para el nuevo objeto
                animationCurves[t] = new Dictionary<string, AnimationCurve>
                {
                    { "localPosition.x", new AnimationCurve() },
                    { "localPosition.y", new AnimationCurve() },
                    { "localPosition.z", new AnimationCurve() },
                    { "localRotation.x", new AnimationCurve() },
                    { "localRotation.y", new AnimationCurve() },
                    { "localRotation.z", new AnimationCurve() },
                    { "localRotation.w", new AnimationCurve() },
                    { "localScale.x", new AnimationCurve() },
                    { "localScale.y", new AnimationCurve() },
                    { "localScale.z", new AnimationCurve() }
                };

                foundNewObjects = true;
                Debug.Log($"Nuevo objeto detectado durante la grabación: {path}");
            }
        }

        if (foundNewObjects)
        {
            Debug.Log($"Se añadieron nuevos objetos a la grabación. Total de objetos: {recordedTransforms.Count}");
        }
    }

    private void RecordFrame()
    {
        if (animationClip == null)
        {
            animationClip = new AnimationClip();
        }

        foreach (Transform t in recordedTransforms)
        {
            // Verificar si el objeto sigue existiendo
            if (t == null) continue;

            string path = transformPaths[t];
            var curves = animationCurves[t];

            // Añadir keyframes a las curvas existentes usando el tiempo relativo
            curves["localPosition.x"].AddKey(recordingTime, t.localPosition.x);
            curves["localPosition.y"].AddKey(recordingTime, t.localPosition.y);
            curves["localPosition.z"].AddKey(recordingTime, t.localPosition.z);

            curves["localRotation.x"].AddKey(recordingTime, t.localRotation.x);
            curves["localRotation.y"].AddKey(recordingTime, t.localRotation.y);
            curves["localRotation.z"].AddKey(recordingTime, t.localRotation.z);
            curves["localRotation.w"].AddKey(recordingTime, t.localRotation.w);

            curves["localScale.x"].AddKey(recordingTime, t.localScale.x);
            curves["localScale.y"].AddKey(recordingTime, t.localScale.y);
            curves["localScale.z"].AddKey(recordingTime, t.localScale.z);

            // Actualizar las curvas en el AnimationClip
            animationClip.SetCurve(path, typeof(Transform), "localPosition.x", curves["localPosition.x"]);
            animationClip.SetCurve(path, typeof(Transform), "localPosition.y", curves["localPosition.y"]);
            animationClip.SetCurve(path, typeof(Transform), "localPosition.z", curves["localPosition.z"]);

            animationClip.SetCurve(path, typeof(Transform), "localRotation.x", curves["localRotation.x"]);
            animationClip.SetCurve(path, typeof(Transform), "localRotation.y", curves["localRotation.y"]);
            animationClip.SetCurve(path, typeof(Transform), "localRotation.z", curves["localRotation.z"]);
            animationClip.SetCurve(path, typeof(Transform), "localRotation.w", curves["localRotation.w"]);

            animationClip.SetCurve(path, typeof(Transform), "localScale.x", curves["localScale.x"]);
            animationClip.SetCurve(path, typeof(Transform), "localScale.y", curves["localScale.y"]);
            animationClip.SetCurve(path, typeof(Transform), "localScale.z", curves["localScale.z"]);
        }
    }

    private string GetRelativePath(Transform root, Transform target)
    {
        if (target == root)
            return "";

        string path = target.name;
        Transform current = target.parent;

        while (current != null && current != root)
        {
            path = current.name + "/" + path;
            current = current.parent;
        }

        return path;
    }

    public void SaveAnimationClip()
    {
        if (animationClip == null)
        {
            Debug.LogWarning("No hay animación para guardar!");
            return;
        }

#if UNITY_EDITOR
        try
        {
            // Validar y limpiar el nombre del archivo
            string fileName = clipName;
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = "RecordedAnimation";
            }
            fileName = string.Join("_", fileName.Split(Path.GetInvalidFileNameChars()));

            // Añadir timestamp si está activado
            if (addTimestampToFileName)
            {
                fileName += "_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
            }

            // Validar y limpiar la ruta de guardado
            string cleanPath = savePath;
            if (string.IsNullOrEmpty(cleanPath))
            {
                cleanPath = "Animations";
            }
            cleanPath = string.Join("_", cleanPath.Split(Path.GetInvalidPathChars()));

            // Construir la ruta completa
            string fullPath = Path.Combine("Assets", cleanPath, fileName + ".anim");

            // Crear el directorio si no existe
            string directoryPath = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
                Debug.Log($"Directorio creado: {directoryPath}");
            }

            // Verificar si el archivo ya existe
            if (File.Exists(fullPath))
            {
                Debug.LogWarning($"¡El archivo {fullPath} ya existe! Se sobrescribirá.");
            }

            // Guardar la animación
            AssetDatabase.CreateAsset(animationClip, fullPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            lastSavedPath = fullPath;
            Debug.Log($"Animación guardada exitosamente en: {fullPath}");

            // Seleccionar el archivo en el Project Window
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<AnimationClip>(fullPath);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error al guardar la animación: {e.Message}\n{e.StackTrace}");
        }
#else
        Debug.LogWarning("Guardar animaciones solo está soportado en el Editor de Unity!");
#endif
    }

    // Método para abrir la carpeta donde se guardan las animaciones
    public void OpenSaveFolder()
    {
#if UNITY_EDITOR
        string path = string.IsNullOrEmpty(lastSavedPath)
            ? Path.Combine("Assets", savePath)
            : Path.GetDirectoryName(lastSavedPath);

        // Asegúrate de que la ruta use "/"
        path = path.Replace("\\", "/");

        // Cargar el objeto carpeta
        DefaultAsset folder = AssetDatabase.LoadAssetAtPath<DefaultAsset>(path);
        if (folder != null)
        {
            EditorGUIUtility.PingObject(folder);
            Selection.activeObject = folder;
        }
        else
        {
            Debug.LogWarning("⚠️ No se pudo encontrar la carpeta: " + path);
        }
#endif
    }

    public void StartRecording()
    {
        isRecording = true;
        recordingStartTime = Time.time; // Guardar el tiempo de inicio
        recordingTime = 0f; // Inicializar el tiempo de grabación
        nextRecordTime = 0f; // El primer frame será en 0
        lastCheckTime = Time.time;
        animationClip = new AnimationClip();
        InitializeRecording();
    }

    public void StopRecording()
    {
        isRecording = false;
        SaveAnimationClip();
    }


#if UNITY_EDITOR
    // Guarda la pose actual de la mano en un nuevo ScriptableObject tipo Pose
    public void SaveCurrentPoseToNewScriptable(string assetPath)
    {
        if (string.IsNullOrEmpty(assetPath))
        {
            Debug.LogError("La ruta del asset no puede estar vacía.");
            return;
        }

        if (targetParent == null)
        {
            Debug.LogError("targetParent no asignado.");
            return;
        }

        // Crear una nueva instancia de PoseScriptable
        HandPose newPose = ScriptableObject.CreateInstance<HandPose>();

        Debug.Log($"{targetParent}, and {targetParent.GetComponent<HandController>()}");
        newPose.poseName = "New Hand Pose";
        newPose.handName = targetParent.name; // Asignar el controlador de mano
        newPose.boneTransforms.Clear();

        // Obtener todos los transforms hijos (excluyendo el padre)
        Transform[] allTransforms = targetParent.GetChild(0).GetComponentsInChildren<Transform>();

        foreach (Transform t in allTransforms)
        {
            // Guardar la posición y rotación local de cada hueso
            BoneTransform bonePose = new BoneTransform(t.name, t.localPosition, t.localRotation);

            newPose.boneTransforms.Add(bonePose);
        }

        // Comprobar si ya existe un asset con ese nombre y añadir un sufijo (n) si es necesario
        string directory = Path.GetDirectoryName(assetPath);
        string filename = Path.GetFileNameWithoutExtension(assetPath);
        string extension = Path.GetExtension(assetPath);
        string uniqueAssetPath = assetPath;
        int counter = 1;
        while (AssetDatabase.LoadAssetAtPath<HandPose>(uniqueAssetPath) != null)
        {
            uniqueAssetPath = Path.Combine(directory, $"{filename} ({counter}){extension}").Replace("\\", "/");
            counter++;
        }

        // Crear el asset en la ruta única
        AssetDatabase.CreateAsset(newPose, uniqueAssetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Nueva pose guardada en el ScriptableObject: " + uniqueAssetPath);

        // Seleccionar el nuevo asset en el Project Window
        Selection.activeObject = AssetDatabase.LoadAssetAtPath<HandPose>(uniqueAssetPath);
    }
#endif

}
