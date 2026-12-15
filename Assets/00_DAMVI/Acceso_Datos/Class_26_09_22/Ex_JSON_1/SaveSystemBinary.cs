using System.IO;
using UnityEngine;

// Para automatizaciones de guardado/cargado en binario, se usa la biblioteca MessagePack C#.
// In this case, we are going to use: FileStream, BinaryWriter, BinaryReader
// These methods doesn't serialize automatically
public class SaveSystemBinary : MonoBehaviour
{
    [Header("Controller")]
    [SerializeField] private BounceController bounceController;

    private string basePath;
    private const string SaveFolderName = "savedBounces";
    private const string SaveFileName = "savedBounces.bin";

    // Used to initialize basePath;
    private void Awake()
    {
        basePath = Application.streamingAssetsPath;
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

        // 2. Serialize and Writes DTO to Binary using the three ideas (Content - Flow - Destiny).
        FileStream stream = new FileStream(filePath, FileMode.Create); // Creates flow to file
        BinaryWriter writer = new BinaryWriter(stream); // Creates the binary writer associated with the flow

        writer.Write(data.savedBounces); // Writing in file, the order matters

        // 3. Closing the writer and the flow
        writer.Close();
        stream.Close();

        // 4. Debug
        Debug.Log($"Binary Saved successfully: {filePath}");
    }

    public void Load()
    {
        string filePath = PathsManager.GetSaveFilePath(basePath, SaveFolderName, SaveFileName);

        if (PathsManager.AssertFile(filePath))
        {
            // 1. Creates the flow to the existing file
            FileStream stream = new FileStream(filePath, FileMode.Open); // The flow has the destiny (file) and the method (open/create)

            // 2. Creates the reader with the specific flow
            BinaryReader reader = new BinaryReader(stream);

            // 3. Deserialize Binary into DTO, with the same order in which they were created
            BounceDto data = new BounceDto();

            data.savedBounces = reader.ReadInt32(); // The reading type has to be the same as the value

            // 4. Closing the reader and the flow
            reader.Close();
            stream.Close();

            // 5. Restore state in the controller.
            bounceController.RestoreState(data);

            // 6. Debug
            Debug.Log($"Loaded successfully: {filePath}");
        }
        else
        {
            Debug.LogWarning($"Cannot load. Save file does not exist: {filePath}");
        }
    }
}
