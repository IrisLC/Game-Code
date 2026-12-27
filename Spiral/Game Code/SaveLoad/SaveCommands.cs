using System;
using System.IO;
using UnityEngine;

public static class SaveCommands
{
    const string DirectoryName = "Saves";
    static string SaveDirectory = Path.Combine(Application.persistentDataPath, DirectoryName);

    public static void SaveAll()
    {
        GameSaveManager.SaveGameData();
        StorySaveManager.SaveStory();
    }

    public static void SaveFile(string FileName, string Contents, bool Overwrite = true, string extension = ".json")
    {
        if (!Directory.Exists(SaveDirectory))
        {
            Directory.CreateDirectory(SaveDirectory);
        }

        string filePath = Path.Combine(SaveDirectory, string.Concat(FileName, extension));

        if (!Overwrite && File.Exists(filePath))
        {
            FileInfo info = new(filePath);
            if (info.Length > 1)
            {
                Debug.LogWarning("Cannot Overwrite file.");
                return;
            }
        }
        File.WriteAllText(filePath, Contents);
    }

    public static string LoadFile(string FileName, string extension = ".json", bool mustExist = false)
    {
        string filePath = Path.Combine(SaveDirectory, string.Concat(FileName, extension));

        if (!File.Exists(filePath))
        {
            if (mustExist)
            {
                throw new ArgumentException($"No file exists at path {filePath}");
            }
            return null;
        }

        return File.ReadAllText(filePath);
    }

    public static void DeleteFile(string FileName, string extension = ".json")
    {
        string filePath = Path.Combine(SaveDirectory, string.Concat(FileName, extension));

        File.Delete(filePath);
    }

    public static void DeleteAll()
    {
        if (IsSaveEmpty())
        {
            return;
        }

        foreach (string filePath in Directory.GetFiles(SaveDirectory))
        {
            File.Delete(filePath);
        }
    }

    public static bool IsSaveEmpty()
    {
        if (!Directory.Exists(SaveDirectory))
        {
            return true;
        }

        return Directory.GetFiles(SaveDirectory).Length == 0;
    }
}
