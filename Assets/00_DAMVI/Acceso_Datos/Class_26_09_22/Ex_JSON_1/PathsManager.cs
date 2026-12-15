using System.IO;
using UnityEngine;

// Paths and Validators
public static class PathsManager
{
    // Paths
    public static string GetSaveFolderPath(string basePath, string saveFolderName)
    {
        return Path.Combine(basePath, saveFolderName);
    }
    public static string GetSaveFilePath(string basePath, string saveFolderName, string saveFileName)
    {
        return Path.Combine(GetSaveFolderPath(basePath, saveFolderName), saveFileName);
    }
    // Validators
    public static void AssertDirectory(string path)
    {
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
            Debug.Log($"Directory created: {path}");
        }
    }
    public static bool AssertFile(string path)
    {
        return File.Exists(path);
    }
}
