using System.IO;
using UnityEngine;

// Does all the processes of saving and loading, connected with UI and BoucneController
// Paths + Validators Logic
// Parser Logic (built in)
// ReadWrite Logic (built in)
// SaveLoad Logic
public class SaveSystemJSON : MonoBehaviour
{
    [Header("Controller")]
    [SerializeField] private BounceController bounceController;

    private string basePath;
    private const string SaveFolderName = "savedBounces";
    private const string SaveFileName = "savedBounces.json";

    // Used to initialize basePath;
    private void Awake()
    {
        basePath = Application.persistentDataPath;
    }

    // --------------------------------------------------------------------
    // Save & Load Logic
    // --------------------------------------------------------------------
    public void Save()
    {
        string folderPath = PathsManager.GetSaveFolderPath(basePath, SaveFolderName);
        string filePath = PathsManager.GetSaveFilePath(basePath, SaveFolderName, SaveFileName);

        PathsManager.AssertDirectory(folderPath);
        
        // 1. Get current state from the controller.
        BounceDto data = bounceController.CaptureState();

        // 2. Serialize DTO to JSON.
        string json = JsonUtility.ToJson(data, true);

        // 3. Write JSON to file.
        File.WriteAllText(filePath, json);

        // 4. Debug
        Debug.Log($"JSON Saved successfully: {filePath}");
    }
    public void Load()
    {
        string filePath = PathsManager.GetSaveFilePath(basePath, SaveFolderName, SaveFileName);

        if (PathsManager.AssertFile(filePath))
        {
            // 1. Read JSON from file
            string json = File.ReadAllText(filePath);

            // 2. Deserialize JSON into DTO.
            BounceDto data = JsonUtility.FromJson<BounceDto>(json);

            // 3. Restore state in the controller.
            bounceController.RestoreState(data);

            // 4. Debug
            Debug.Log($"Loaded successfully: {filePath}");
        }
        else
        {
            Debug.LogWarning($"Cannot load. Save file does not exist: {filePath}");
        }
    }
}
