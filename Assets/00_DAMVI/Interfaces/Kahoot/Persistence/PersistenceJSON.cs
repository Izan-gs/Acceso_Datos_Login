using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// GenerateKahootId(title) -> delega la generación en PathsManager.
/// GetAvailableKahoots() Descubre y carga los Kahoots predeterminados y los del usuario.
/// LoadKahoot(path) Lee un cuestionario concreto desde una ruta.
/// SaveKahoot(kahoot, kahootId) Guarda un cuestionario en la carpeta persistente utilizando el ID recibido.
/// ValidateKahoot() Comprueba que los datos deserializados son utilizables.
/// ReportError() Solicita a KahootPersistance la generación del informe.
/// </summary>
public class PersistenceJSON
{
    private readonly IPathsManager pathsManager; // Clase usada para pedir paths y validarlos
    private readonly string basePath; // Ruta de guardado/cargado

    private const string KahootFolderName = "Kahoots"; // Save Folder
    private const string ResourcesFolderName = "Kahoots"; // Resources Folder

    // Constructor
    public PersistenceJSON(IPathsManager pathsManager, string basePath)
    {
        this.pathsManager = pathsManager;
        this.basePath = basePath;
    }

    // ---------------------------------------------------------
    // AVAILABLE KAHOOTS
    // ---------------------------------------------------------

    public List<KahootEntry> GetAvailableKahoots()
    {
        List<KahootEntry> availableKahoots = new List<KahootEntry>();

        // Load default Kahoots from Resources.
        TextAsset[] defaultFiles = Resources.LoadAll<TextAsset>(
            ResourcesFolderName
        );

        foreach (TextAsset file in defaultFiles)
        {
            KahootDTO kahoot = DeserializeKahoot(
                file.text,
                file.name + ".json"
            );

            if (kahoot != null)
            {
                // Kahoots predeterminados
                KahootEntry entry = new KahootEntry(
                    kahoot,
                    file.name,
                    false
                );

                availableKahoots.Add(entry);
            }
        }

        // Load user Kahoots from persistentDataPath.
        string folderPath = pathsManager.GetSaveFolderPath(
            basePath,
            KahootFolderName
        );

        try
        {
            pathsManager.AssertDirectory(folderPath);

            string[] files = Directory.GetFiles(
                folderPath,
                "*.json"
            );

            foreach (string filePath in files)
            {
                KahootDTO kahoot = LoadKahoot(filePath);

                if (kahoot != null)
                {
                    // Transforma una ruta en el nombre del archivo para el ID
                    string kahootId = Path.GetFileNameWithoutExtension(
                        filePath
                    );

                    KahootEntry entry = new KahootEntry(
                        kahoot,
                        kahootId,
                        true
                    );

                    availableKahoots.Add(entry);
                }
            }
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"[PersistenceJSON] Failed to retrieve user Kahoots: {exception}"
            );
        }

        return availableKahoots;
    }


    // ---------------------------------------------------------
    // LOAD KAHOOT
    // ---------------------------------------------------------

    public KahootDTO LoadKahoot(string filePath)
    {
        KahootDTO kahoot = null;

        try
        {
            if (!string.IsNullOrWhiteSpace(filePath) &&
                pathsManager.AssertFile(filePath))
            {
                string json = File.ReadAllText(filePath);

                kahoot = DeserializeKahoot(
                    json,
                    Path.GetFileName(filePath)
                );
            }
            else
            {
                Debug.LogWarning(
                    $"[PersistenceJSON] Kahoot file not found: {filePath}"
                );
            }
        }
        catch (Exception exception)
        {
            ReportError(
                Path.GetFileName(filePath),
                "ReadError",
                "The Kahoot file could not be read from disk.",
                exception.Message
            );
        }

        return kahoot;
    }

    // ---------------------------------------------------------
    // SAVE KAHOOT
    // ---------------------------------------------------------

    public bool CreateKahoot(KahootDTO kahoot, out string kahootId)
    {
        kahootId = string.Empty;

        bool created = false;

        string validationError = ValidateKahoot(kahoot);

        if (string.IsNullOrEmpty(validationError))
        {
            string generatedId = pathsManager.GenerateUniqueId(kahoot.title);

            string folderPath = pathsManager.GetSaveFolderPath(
                basePath,
                KahootFolderName
            );

            string filePath = pathsManager.GetSaveFilePath(
                basePath,
                KahootFolderName,
                generatedId + ".json"
            );

            // Prevent an accidental overwrite if the ID already exists.
            while (pathsManager.AssertFile(filePath))
            {
                generatedId = pathsManager.GenerateUniqueId(kahoot.title);

                filePath = pathsManager.GetSaveFilePath(
                    basePath,
                    KahootFolderName,
                    generatedId + ".json"
                );
            }

            created = SaveKahoot(kahoot, generatedId);

            if (created)
            {
                kahootId = generatedId;
            }
        }
        else
        {
            Debug.LogWarning(
                $"[PersistenceJSON] Kahoot could not be created: {validationError}"
            );
        }

        return created;
    }

    public bool UpdateKahoot(KahootDTO kahoot, string kahootId)
    {
        bool updated = false;

        string validationError = ValidateKahoot(kahoot);

        if (string.IsNullOrEmpty(validationError))
        {
            if (!pathsManager.IsValidFileName(kahootId))
            {
                validationError = "The Kahoot ID is invalid.";
            }
            else
            {
                string filePath = pathsManager.GetSaveFilePath(
                    basePath,
                    KahootFolderName,
                    kahootId + ".json"
                );

                if (!pathsManager.AssertFile(filePath))
                {
                    validationError = "The Kahoot file to edit does not exist.";
                }
            }
        }

        if (string.IsNullOrEmpty(validationError))
        {
            updated = SaveKahoot(kahoot, kahootId);
        }
        else
        {
            Debug.LogWarning(
                $"[PersistenceJSON] Kahoot could not be updated: {validationError}"
            );
        }

        return updated;
    }

    private bool SaveKahoot(KahootDTO kahoot, string kahootId)
    {
        bool saved = false;

        string validationError = ValidateKahoot(kahoot);

        if (string.IsNullOrEmpty(validationError))
        {
            if (!pathsManager.IsValidFileName(kahootId))
            {
                validationError = "The Kahoot ID is invalid.";
            }
        }

        if (string.IsNullOrEmpty(validationError))
        {
            try
            {
                string folderPath = pathsManager.GetSaveFolderPath(
                    basePath,
                    KahootFolderName
                );

                pathsManager.AssertDirectory(folderPath);

                string filePath = pathsManager.GetSaveFilePath(
                    basePath,
                    KahootFolderName,
                    kahootId + ".json"
                );

                string json = JsonUtility.ToJson(kahoot, true);

                File.WriteAllText(filePath, json);

                Debug.Log(
                    $"[PersistenceJSON] Kahoot saved successfully: {filePath}"
                );

                saved = true;
            }
            catch (Exception exception)
            {
                ReportError(
                    kahootId + ".json",
                    "WriteError",
                    "The Kahoot JSON file could not be saved.",
                    exception.Message
                );
            }
        }
        else
        {
            Debug.LogWarning(
                $"[PersistenceJSON] Kahoot could not be saved: {validationError}"
            );
        }

        return saved;
    }

    // ---------------------------------------------------------
    // JSON DESERIALIZATION
    // ---------------------------------------------------------

    private KahootDTO DeserializeKahoot(string json, string fileName)
    {
        KahootDTO kahoot = null;

        try
        {
            if (!string.IsNullOrWhiteSpace(json))
            {
                kahoot = JsonUtility.FromJson<KahootDTO>(json);

                string validationError = ValidateKahoot(kahoot);

                if (!string.IsNullOrEmpty(validationError))
                {
                    ReportError(
                        fileName,
                        "InvalidData",
                        validationError,
                        "The JSON could not produce a valid Kahoot."
                    );

                    kahoot = null;
                }
            }
            else
            {
                ReportError(
                    fileName,
                    "EmptyFile",
                    "The Kahoot JSON file is empty.",
                    "No JSON content was found."
                );
            }
        }
        catch (Exception exception)
        {
            ReportError(
                fileName,
                "InvalidFormat",
                "The Kahoot JSON file has an invalid format or is corrupted.",
                exception.Message
            );

            kahoot = null;
        }

        return kahoot;
    }

    // ---------------------------------------------------------
    // DATA VALIDATION
    // ---------------------------------------------------------

    /// <summary>
    /// DTO nulo
    /// Título vacío
    /// Lista de preguntas nula o vacía
    /// Pregunta nula
    /// Enunciado vacío
    /// Menos de 2 respuestas
    /// Índice de respuesta correcta fuera de rango
    /// Duración 0 o negativa
    /// Duración NaN o infinita
    /// Respuestas vacías o con espacios
    /// </summary>
    /// <param name="kahoot"></param>
    /// <returns></returns>
    private string ValidateKahoot(KahootDTO kahoot)
    {
        string validationError = string.Empty;

        if (kahoot == null)
        {
            validationError = "The Kahoot data is null.";
        }
        else if (string.IsNullOrWhiteSpace(kahoot.title))
        {
            validationError = "The Kahoot title is missing.";
        }
        else if (kahoot.questions == null || kahoot.questions.Count == 0)
        {
            validationError = "The Kahoot does not contain any questions.";
        }
        else
        {
            for (int i = 0;
                 i < kahoot.questions.Count &&
                 string.IsNullOrEmpty(validationError);
                 i++)
            {
                KahootQuestionDTO question = kahoot.questions[i];

                if (question == null)
                {
                    validationError = $"Question {i + 1} is null.";
                }
                else if (string.IsNullOrWhiteSpace(question.statement))
                {
                    validationError = $"Question {i + 1} has no statement.";
                }
                else if (question.answers == null || question.answers.Count < 2)
                {
                    validationError = $"Question {i + 1} has fewer than two answers.";
                }
                else if (
                    question.correctAnswerIndex < 0 ||
                    question.correctAnswerIndex >= question.answers.Count
                )
                {
                    validationError = $"Question {i + 1} has an invalid correct answer index.";
                }
                else if (
                    question.duration <= 0f ||
                    float.IsNaN(question.duration) ||
                    float.IsInfinity(question.duration)
                )
                {
                    validationError = $"Question {i + 1} has an invalid duration.";
                }
                else
                {
                    for (int j = 0;
                         j < question.answers.Count &&
                         string.IsNullOrEmpty(validationError);
                         j++)
                    {
                        if (string.IsNullOrWhiteSpace(question.answers[j]))
                        {
                            validationError =
                                $"Question {i + 1}, answer {j + 1} is empty.";
                        }
                    }
                }
            }
        }

        return validationError;
    }

    public string GenerateKahootId(string title)
    {
        return pathsManager.GenerateUniqueId(title);
    }

    // ---------------------------------------------------------
    // ERROR REPORTING
    // ---------------------------------------------------------

    private void ReportError(
        string fileName,
        string errorType,
        string description,
        string exceptionMessage)
    {
        PersistenceReportDTO report = new PersistenceReportDTO
        {
            system = "JSON",
            fileName = fileName,
            errorType = errorType,
            description = description,
            exceptionMessage = exceptionMessage
        };

        try
        {
            KahootPersistance.Instance.TXT.GenerateReport(report);
        }
        catch (Exception exception)
        {
            // Reporting must not interrupt the remaining Kahoot loading process.
            Debug.LogError(
                "[PersistenceJSON] Could not access the report system.\n" +
                exception
            );
        }
    }
}
