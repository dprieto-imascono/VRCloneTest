#if UNITY_EDITOR

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class NameListWindow : EditorWindow
{
    private NameFolderList nameFolderList;
    private string searchQuery = "";
    private Vector2 scrollPos;
    private Dictionary<string, bool> folderStates = new Dictionary<string, bool>();

    [MenuItem("Tools/Name List Search")]
    public static void ShowWindow()
    {
        GetWindow<NameListWindow>("Name List Search");
    }

    private void OnEnable()
    {
        // Cargar el ScriptableObject desde el archivo
        nameFolderList = AssetDatabase.LoadAssetAtPath<NameFolderList>("Assets/Editor/NameFolderList.asset");

        if (nameFolderList == null)
        {
            Debug.LogWarning("NameFolderList asset not found! Please create it in Assets/Editor.");
            return;
        }

        if(nameFolderList.folders.Count == 0) return;

        // Inicializar el estado de las carpetas (expandido/colapsado)
        foreach (var folder in nameFolderList.folders)
        {
            if (!folderStates.ContainsKey(folder.folderName))
            {
                folderStates.Add(folder.folderName, true);  // Por defecto, todas las carpetas están expandidas
            }
        }
    }

    private void OnGUI()
    {
        GUILayout.Label("Search and List Names", EditorStyles.boldLabel);

        // Campo de búsqueda
        searchQuery = EditorGUILayout.TextField("Search", searchQuery);

        GUILayout.Space(10);

        if (nameFolderList != null)
        {
            // Mostrar la lista de carpetas y nombres del ScriptableObject
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            foreach (var folder in nameFolderList.folders)
            {
                // Dibujar la carpeta con capacidad de expandir/colapsar
                folderStates[folder.folderName] = EditorGUILayout.Foldout(folderStates[folder.folderName], folder.folderName);

                if (folderStates[folder.folderName])  // Si la carpeta está expandida
                {
                    foreach (string item in folder.items)
                    {
                        // Mostrar solo los elementos que coincidan con la búsqueda
                        if (string.IsNullOrEmpty(searchQuery) || item.ToLower().Contains(searchQuery.ToLower()))
                        {
                            if (GUILayout.Button(item))
                            {
                                FindObjectByName(item);
                            }
                        }
                    }
                }
            }

            EditorGUILayout.EndScrollView();
        }
        else
        {
            GUILayout.Label("No NameFolderList asset found.");
        }
    }

    // Método para buscar objetos en la escena activa por nombre
    private void FindObjectByName(string name)
    {
        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            if (obj.hideFlags == HideFlags.None && obj.name == name)
            {
                Selection.activeGameObject = obj;
                EditorGUIUtility.PingObject(obj);
                return;
            }
        }

        Debug.LogWarning($"Object with name '{name}' not found in the scene.");
    }
}

#endif