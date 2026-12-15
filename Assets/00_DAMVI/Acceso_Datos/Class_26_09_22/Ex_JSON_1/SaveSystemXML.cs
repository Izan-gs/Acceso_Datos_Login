using System.IO;
using UnityEngine;
using System.Xml.Serialization;
using System.Xml;

// Does all the processes of saving and loading, connected with UI and BoucneController
// Paths + Validators Logic
// Parser Logic
// ReadWrite Logic
// SaveLoad Logic
public class SaveSystemXML : MonoBehaviour
{
    [Header("Controller")]
    [SerializeField] private BounceController bounceController;

    private string basePath;
    private const string SaveFolderName = "savedBounces";
    private const string SaveFileName = "savedBounces.xml";

    // Used to initialize basePath;
    private void Awake()
    {
        basePath = Application.streamingAssetsPath;
    }

    // ====================================================================
    // METHOD A: MANUAL FLOW (ClassWork)
    // ====================================================================
    #region MANUAL_METHOD
    // --------------------------------------------------------------------
    // Read & Write XML Logic
    // Manipulates XML nodes manually
    // Substitution of File.ReadAllText and File.WriteAllText
    // --------------------------------------------------------------------
    // Reads file node by node and reconstructs the DTO manually
    private BounceDto ReadXmlManually(string path)
    {
        BounceDto loadedData = new BounceDto();
        
        try
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(path); // loading xml doc

            XmlNodeList playerList = xmlDoc.GetElementsByTagName("player");

            foreach (XmlNode playerInfo in playerList)
            {
                XmlNodeList playerContent = playerInfo.ChildNodes;
                int bounces = 0;

                foreach (XmlNode content in playerContent)
                {
                    // If we find <bounces> label we extract its value
                    if (content.Name == "bounces")
                    {
                        bounces = int.Parse(content.InnerText);
                        loadedData.savedBounces = bounces;
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[Manual Read] Error at reading XML: {ex.Message}");
        }

        return loadedData;
    }
    // Writes file node by node manually
    public void WriteXmlManually(string path, int bouncesValue)
    {
        XmlDocument xmlDoc = new XmlDocument();

        // Crear elemento raíz y añadirlo al documento
        XmlElement root = xmlDoc.CreateElement("player");
        xmlDoc.AppendChild(root);

        // Crear el campo y añadirlo a la raíz
        XmlElement bouncesNode = xmlDoc.CreateElement("bounces");
        bouncesNode.InnerText = bouncesValue.ToString();
        root.AppendChild(bouncesNode);

        xmlDoc.Save(path); // Saves xml document into disk
    }
    // --------------------------------------------------------------------
    // Save & Load Logic
    // Manages paths, checks existing directories and writes/reads at a disk level
    // --------------------------------------------------------------------
    public void SaveManual()
    {
        string folderPath = PathsManager.GetSaveFolderPath(basePath, SaveFolderName);
        string filePath = PathsManager.GetSaveFilePath(basePath, SaveFolderName, SaveFileName);

        PathsManager.AssertDirectory(folderPath);

        // 1. Captures the current state
        BounceDto data = bounceController.CaptureState();

        // 2. Writing giving the int that needs
        WriteXmlManually(filePath, data.savedBounces);

        Debug.Log($"[ClassWork] Completed manually save in: {filePath}");
    }
    public void LoadManual()
    {
        string filePath = PathsManager.GetSaveFilePath(basePath, SaveFolderName, SaveFileName);

        if (PathsManager.AssertFile(filePath))
        {
            // 1. We read the file manually to obtain structured DTO
            BounceDto data = ReadXmlManually(filePath);

            // 2. Restauramos el estado en el juego
            bounceController.RestoreState(data);

            Debug.Log($"[ClassWork] Completed manually load in: {filePath}");
        }
    }
    #endregion
    
    


    // ====================================================================
    // METHOD B: AUTOMATIC FLOW
    // ====================================================================
    #region METHOD_AUTOMATIC
    // --------------------------------------------------------------------
    // XML Parser
    // Generic serializator, pure translator from C# to XML text (and vice versa)
    // In JSON we use JsonUtility instead
    // --------------------------------------------------------------------
    // Converts any DTO object to XML text, so serializes to XML
    private string SerializeToXml<T>(T dataObject)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(T));

        // Config for "Pretty Print" (IndentChars = "  ", NewLineOnAttributes = false)
        XmlWriterSettings settings = new XmlWriterSettings { Indent = true };

        // Avoid adding useless headers and namespaces from .NET
        XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces();
        namespaces.Add(string.Empty, string.Empty);

        // Logic
        using (StringWriter stringWriter = new StringWriter())
        {
            using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter, settings))
            {
                serializer.Serialize(xmlWriter, dataObject, namespaces);
                return stringWriter.ToString();
            }
        }
    }
    // Converts XML text back to any DTO object, so deserializes from XML
    private T DeserializeFromXml<T>(string xmlText)
    {
        // Default variable to return
        T result = default(T);

        // Error Control
        if (!string.IsNullOrEmpty(xmlText))
        {
            try
            {
                // Logic
                XmlSerializer serializer = new XmlSerializer(typeof(T));
                using (StringReader stringReader = new StringReader(xmlText))
                {
                    result = (T)serializer.Deserialize(stringReader);
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[Cargar] Error al procesar el XML: {ex.Message}");
            }
        }
        else
        {
            Debug.LogWarning("[Cargar] El archivo XML proporcionado está vacío.");
        }

        return result;
    }
    // --------------------------------------------------------------------
    // Save & Load Logic
    // Manages paths, checks existing directories and writes/reads at a disk level
    // --------------------------------------------------------------------
    public void SaveAutomatic()
    {
        string folderPath = PathsManager.GetSaveFolderPath(basePath, SaveFolderName);
        string filePath = PathsManager.GetSaveFilePath(basePath, SaveFolderName, SaveFileName);

        PathsManager.AssertDirectory(folderPath);

        // 1. Get current state from the controller.
        BounceDto data = bounceController.CaptureState();

        // 2. Serialize DTO to XML.
        string xmlContent = SerializeToXml<BounceDto>(data);

        // 3. Write XML to file.
        File.WriteAllText(filePath, xmlContent);

        // 4. Debug
        Debug.Log($"[Automatic] Saved successfully: {filePath}");
    }

    public void LoadAutomatic()
    {
        string filePath = PathsManager.GetSaveFilePath(basePath, SaveFolderName, SaveFileName);

        // 1. Validating if file exists
        if (PathsManager.AssertFile(filePath))
        {
            // 2. Read XML from file
            string xmlContent = File.ReadAllText(filePath);

            // 3. Deserialize XML into DTO.
            BounceDto data = DeserializeFromXml<BounceDto>(xmlContent);

            // 4. Restore state in the controller.
            bounceController.RestoreState(data);

            // 5. Debug
            Debug.Log($"[Automatic] Loaded successfully: {filePath}");
        }
        else
        {
            Debug.LogWarning($"Cannot load. Save file does not exist: {filePath}");
        }
    }
    #endregion
}