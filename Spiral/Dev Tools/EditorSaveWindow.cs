using System.IO;
using UnityEditor;
using UnityEngine;

public class EditorSaveWindow : EditorWindow
{
    [MenuItem("Tools/Save Viewer")]
    public static void GetWindow()
    {
        GetWindow<EditorSaveWindow>();
    }

    void OnEnable()
    {
        SaveDirectory = Path.Combine(Application.persistentDataPath, DirectoryName);
    }

    const string DirectoryName = "Saves";
    static string SaveDirectory;

    void OnGUI()
    {
        if (GUILayout.Button("Open Save Location"))
        {
            if (!Directory.Exists(SaveDirectory))
            {
                Directory.CreateDirectory(SaveDirectory);
            }

            EditorUtility.RevealInFinder(SaveDirectory);
        }

        if (SaveCommands.IsSaveEmpty())
        {
            GUILayout.Label("Directory is Empty");
        }
        else
        {
            FileInfo info = new(Path.Combine(SaveDirectory, string.Concat("Game", ".json")));
            GUILayout.Label($"Game Save File Size: {info.Length} bytes");
            if (GUILayout.Button("Clear Game Save"))
            {
                SaveCommands.DeleteFile("Game");
            }
            info = new(Path.Combine(SaveDirectory, string.Concat("Story", ".json")));
            GUILayout.Label($"Story Save File Size: {info.Length} bytes");
            if (GUILayout.Button("Clear Story Save"))
            {
                SaveCommands.DeleteFile("Story");
            }

            GUILayout.Space(5);

            if (GUILayout.Button("Clear Save"))
            {
                SaveCommands.DeleteAll();
            }
        }
    }
}
