using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.IO;

public enum Category
{
    Veterinary = 0
}

public enum PlayersAction
{
    Button,
    Grab,
    End,
    Action,
    Scene
}

public enum Name
{
    Scene1_Button_Start_Experience,
}

public class Analytics : MonoBehaviour
{
    public static Analytics Instance;

    [SerializeField]
    private string matomoURL = "https://matomo.imascono.com/matomo.php"; // Reemplaza con la URL de tu instancia de Matomo
    [SerializeField]
    private string siteId = "141"; // Reemplaza con el ID de tu sitio en Matomo

    [SerializeField]
    bool allowAnaliticsMatomo;
    [SerializeField]
    bool allowAnaliticsTXT;

    Dictionary<string, int> states = new Dictionary<string, int>();
    string path;

    private void Awake()
    {
        Instance = this;

        if (!allowAnaliticsTXT) return;

        path = Path.Combine(Application.persistentDataPath, "Analitics.txt");

        if (!File.Exists(path))
        {
            StreamWriter writer = new StreamWriter(path);

            string keyString = "";
            //Generate Initial Structure for txt
            for (int categoryIndex = 0; categoryIndex < Category.GetNames(typeof(Category)).Length; categoryIndex++)
            {
                for (int playerActionIndex = 0; playerActionIndex < PlayersAction.GetNames(typeof(PlayersAction)).Length; playerActionIndex++)
                {
                    for (int nameIndex = 0; nameIndex < Name.GetNames(typeof(Name)).Length; nameIndex++)
                    {
                        keyString += Category.GetNames(typeof(Category))[categoryIndex].ToString() + "_"
                        + PlayersAction.GetNames(typeof(PlayersAction))[playerActionIndex].ToString() + "_"
                        + Name.GetNames(typeof(Name))[nameIndex].ToString() + ":0\n";

                        print(Category.GetNames(typeof(Category))[categoryIndex].ToString() + "_"
                        + PlayersAction.GetNames(typeof(PlayersAction))[playerActionIndex].ToString() + "_"
                        + Name.GetNames(typeof(Name))[nameIndex].ToString() + ":0\n");
                    }
                }
            }

            writer.Write(keyString);

            writer.Close();
        }

        states = ReadFile();
    }

    public void TrackEvent(Category category, PlayersAction action, Name name, int value = 1)
    {
        if (allowAnaliticsMatomo)
        {
            Debug.Log($"Sending event {category}, {action}, {name}, {value}");
            StartCoroutine(SendMatomoEvent(category.ToString(), action.ToString(), name.ToString(), value));
        }
        else
        {
            Debug.Log($"Matomo is not allowed");
        }


        if (allowAnaliticsTXT)
        {
            Debug.Log($"Writting event {category}, {action}, {name}, {value}");
            SetEvent(category, action, name);
        }
        else
        {
            Debug.Log($"TXT is not allowed");
        }
    }

    private IEnumerator SendMatomoEvent(string category, string action, string name, int value)
    {
        string eventData = string.Format(
            "idsite={0}&rec=1&e_c={1}&e_a={2}&e_n={3}&e_v=1",
            siteId, UnityWebRequest.EscapeURL(category), UnityWebRequest.EscapeURL(action),
            UnityWebRequest.EscapeURL(name)
        );


        UnityWebRequest request = new UnityWebRequest(matomoURL + "?" + eventData, UnityWebRequest.kHttpVerbPOST);
        request.SetRequestHeader("Content-Type", "application/x-www-form-urlencoded");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            print("[Analitics.cs]: Error al enviar el evento a Matomo: " + request.error);
        }
        else
        {
            print("[Analitics.cs]: Evento enviado exitosamente a Matomo.");
        }
    }

    public Dictionary<string, int> ReadFile()
    {
        StreamReader reader = new StreamReader(path);

        string text = reader.ReadToEnd();

        reader.Close();

        Dictionary<string, int> states = new Dictionary<string, int>();

        string[] lines = text.Split("\n");

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Length == 0) continue;

            string[] values = lines[i].Split(":");

            states.Add(values[0], int.Parse(values[1]));
        }

        return states;

    }


    public void SetEvent(Category category, PlayersAction action, Name name)
    {
        string keyString = category.ToString() + "_" + action.ToString() + "_" + name.ToString();

        if (states.TryGetValue(keyString, out int result))
        {
            Debug.Log(keyString + ":" + result);

            result++;

            states[keyString] = result;

            WriteInFile();
        }
        else
        {
            print("Key { " + keyString + " } not found ");
        }
    }


    public void WriteInFile()
    {

        string text = "";

        foreach (KeyValuePair<string, int> entry in states)
        {
            text += entry.Key + ":" + entry.Value + "\n";
        }

        StreamWriter writer = new StreamWriter(path);

        writer.Write(text);

        writer.Close();
    }

}
