using System;
using System.IO;
using UnityEngine;

// Izan Gracia Salcedo
// FileStream -> Read/Write Binary files.
// StreamWriter / StreamReader -> Read/Write Text files.
// File -> Static methods to simplify ordinary tasks, like creation, copy, deletion, movement and opening individual files.
// Directory -> Static methods to create, move and enummerate through directories and subdirectories.
// Path -> Static methods to process file path and directory path strings safely and efficiently.

public class CRUD_1 : MonoBehaviour
{
    private const string SaveFolderName = "SaveGames";
    private const string CopiesFolderName = "Copias";
    private const string MovedFolderName = "ArchivosMovidos";

    private const string SaveFileName = "SaveGame.sav";
    private const string CopyFileName = "SaveGameCopies.sav";
    private const string MovedFileName = "SaveGameMoved.sav";

    // partidas guardadas --> /LocalLow/NombreEmpresa/SaveGames
    // usar Application.persistentDataPath en vez de Application.dataPath

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DebugPaths();

        CreateSaveFile();
        CopySaveFile();
        MoveSaveFile();
    }
    ///--------------------------------------------------------------------------------------------------------------------------------- REFERENCE
    // FOLDER reference
    // SaveGames/
    public string GetSaveFolderPath()
    {
        return Path.Combine(Application.dataPath, SaveFolderName);
    }
    // SaveGames/Copias/
    public string GetCopiesFolderPath()
    {
        return Path.Combine(GetSaveFolderPath(), CopiesFolderName);
    }
    // SaveGames/ArchivosMovidos/
    public string GetMovedFolderPath()
    {
        return Path.Combine(GetSaveFolderPath(), MovedFolderName);
    }
    // FILE reference
    // SaveGames/SaveGame.sav
    public string GetSaveFilePath()
    {
        return Path.Combine(GetSaveFolderPath(), SaveFileName);
    }
    // SaveGames/Copias/SaveGameCopy.sav
    public string GetCopyFilePath()
    {
        return Path.Combine(GetCopiesFolderPath(), CopyFileName);
    }
    // SaveGames/ArchivosMovidos/SaveGameMoved.sav
    public string GetMovedFilePath()
    {
        return Path.Combine(GetMovedFolderPath(), MovedFileName);
    }

    ///---------------------------------------------------------------------------------------------------------------------------------

    ///--------------------------------------------------------------------------------------------------------------------------------- ASSERTION
    // Creates the directory if doesn't exists and shows a message in debuglog.
    private void EnsureDirectory(string path)
    {
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
            Debug.Log($"Directory created: {path}");
        }
    }
    
    // Returns true if the main save file exists.
    private bool FileExists(string path)
    {
        return File.Exists(path);
    }
    ///---------------------------------------------------------------------------------------------------------------------------------

    ///--------------------------------------------------------------------------------------------------------------------------------- EXECUTION
    // --------------------------------------------------------------------
    // SAVE
    // --------------------------------------------------------------------
    public void CreateSaveFile()
    {
        EnsureDirectory(GetSaveFolderPath());

        string path = GetSaveFilePath();

        using (FileStream fileStream = new FileStream(path, FileMode.Create))
        {
            using (StreamWriter writer = new StreamWriter(fileStream))
            {
                writer.WriteLine("Description Successfully Created");
            }
        }

        Debug.Log($"File created: {path}");
    }
    // --------------------------------------------------------------------
    // COPY
    // --------------------------------------------------------------------
    public void CopySaveFile()
    {
        // The destination directory must exist.
        EnsureDirectory(GetCopiesFolderPath());

        string sourcePath = GetSaveFilePath();
        string destinationPath = GetCopyFilePath();

        if (FileExists(sourcePath))
        {
            File.Copy(sourcePath, destinationPath, true);

            Debug.Log($"File copied to: {destinationPath}");
        }
        else
        {
            Debug.LogWarning(
                $"Cannot copy. Source file does not exist: {sourcePath}"
            );
        }
    }
    // --------------------------------------------------------------------
    // MOVE
    // --------------------------------------------------------------------
    public void MoveSaveFile()
    {
        // The destination directory must exist.
        EnsureDirectory(GetMovedFolderPath());

        string sourcePath = GetSaveFilePath();
        string destinationPath = GetMovedFilePath();

        if (FileExists(sourcePath))
        {
            if (!FileExists(destinationPath))
            {
                File.Move(sourcePath, destinationPath);

                Debug.Log($"File moved to: {destinationPath}");
            }
            else
            {
                Debug.LogWarning(
                    $"Cannot move. Destination file already exists: {destinationPath}"
                );
            }
        }
        else
        {
            Debug.LogWarning(
                $"Cannot move. Source file does not exist: {sourcePath}"
            );
        }
    }
    // --------------------------------------------------------------------
    // DELETE
    // --------------------------------------------------------------------
    public void DeleteSaveFile()
    {
        string path = GetSaveFilePath();

        if (FileExists(path))
        {
            File.Delete(path);

            Debug.Log($"File deleted: {path}");
        }
        else
        {
            Debug.LogWarning(
                $"Cannot delete. File does not exist: {path}"
            );
        }
    }
    ///---------------------------------------------------------------------------------------------------------------------------------

    ///--------------------------------------------------------------------------------------------------------------------------------- OTHER
    void DebugPaths()
    {
        // puede ser util
        Debug.Log(Application.dataPath); //Carpeta Assets

        // util 100%
        Debug.Log(Application.persistentDataPath); //Carpeta oculta (AppData = "profundo")
        Debug.Log(Application.streamingAssetsPath); //Carpeta (streamingAssetsPath)

        // no interesa
        Debug.Log(Application.consoleLogPath);
        Debug.Log(Application.temporaryCachePath);
    }
}
