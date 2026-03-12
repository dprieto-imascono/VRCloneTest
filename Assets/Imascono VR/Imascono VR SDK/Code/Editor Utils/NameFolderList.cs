using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NameFolderList", menuName = "Custom/Name Folder List", order = 1)]
public class NameFolderList : ScriptableObject
{
    [System.Serializable]
    public class Folder
    {
        public string folderName;  // El nombre de la carpeta
        public List<string> items = new List<string>();  // Los nombres dentro de la carpeta
    }

    public List<Folder> folders = new List<Folder>();
}
