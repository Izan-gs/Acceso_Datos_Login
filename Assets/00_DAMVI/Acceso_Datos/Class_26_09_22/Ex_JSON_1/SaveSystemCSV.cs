using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveSystemCSV : MonoBehaviour
{
    [Header("Controller")]
    [SerializeField] private BounceController bounceController;

    private string basePath;
    private const string SaveFolderName = "savedBounces";
    private const string SaveFileName = "savedBounces.csv";

    // Used to initialize basePath;
    private void Awake()
    {
        basePath = Application.streamingAssetsPath;
    }


    // --------------------------------------------------------------------
    // CSV Reader Logic
    // --------------------------------------------------------------------
    public List<string[]> ReadCSV(string path)
    {
        var result = new List<string[]>();
        foreach (var line in File.ReadAllLines(path))
        {
            result.Add(line.Split(','));
        }
        return result;
    }
    

    // --------------------------------------------------------------------
    // CSV Parser Logic
    // --------------------------------------------------------------------
    private string SerializeToCSV(BounceDto data)
    {
        // Header with var name and row with real value
        string header = "savedBounces";
        string row = data.savedBounces.ToString();

        // Returnoing both lines merged separated by line break
        return $"{header}\n{row}";
    }

    private BounceDto DeserializeFromCSV(string csvContent)
    {
        // 1. Spread text by line break
        string[] lines = csvContent.Split('\n');

        // lines[0] is the header ("savedBounces")
        // lines[1] contains the real value (example: "5")
        string valorString = lines[1].Trim(); // .Trim() clears empty spaces

        // 2. Create the DTO and parser string to int
        BounceDto data = new BounceDto();
        data.savedBounces = int.Parse(valorString);

        return data;
    }

    private BounceDto DeserializeCSVWithReader(List<string[]> csvData)
    {
        BounceDto data = new BounceDto();

        // csvData[0] is the header ("savedBounces")
        // csvData[1] is the first row of data
        // csvData[1][0] is the first column of that row (number)
        string stringValue = csvData[1][0];

        data.savedBounces = int.Parse(stringValue.Trim());
        return data;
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

        // 2. Serialize DTO to CSV.
        string csv = SerializeToCSV(data);

        // 3. Write CSV to file.
        File.WriteAllText(filePath, csv);

        // 4. Debug
        Debug.Log($"CSV Saved successfully: {filePath}");
    }

    public void Load()
    {
        string filePath = PathsManager.GetSaveFilePath(basePath, SaveFolderName, SaveFileName);

        if (PathsManager.AssertFile(filePath))
        {
            //// 1. Read CSV from file
            //string csv = File.ReadAllText(filePath);

            //// 2. Deserialize CSV into DTO.
            //BounceDto data = DeserializeFromCSV(csv);

            // 1. Read CSV from file
            List<string[]> rawData = ReadCSV(filePath);

            // 2. Deserialize raw data into DTO
            BounceDto data = DeserializeCSVWithReader(rawData);

            // 3. Restore state in the controller.
            bounceController.RestoreState(data);

            // 4. Debug
            Debug.Log($"CSV Loaded successfully: {filePath}");
        }
        else
        {
            Debug.LogWarning($"Cannot load CSV. Save file does not exist: {filePath}");
        }
    }
}
