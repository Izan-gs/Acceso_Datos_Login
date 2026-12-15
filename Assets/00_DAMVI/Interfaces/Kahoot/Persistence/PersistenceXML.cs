using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using UnityEngine;

/// <summary>
/// LoadLeaderboard(kahootId) Cargar una clasificación desde XML.
/// SaveLeaderboard(leaderboard) Guardar una clasificación completa.
/// ValidateLeaderboard() Validar la estructura y los datos.
/// CreateEmptyLeaderboard(kahootId) Crear una clasificación vacía válida.
/// ReportError() Solicitar informes al sistema TXT.
/// </summary>
public class PersistenceXML
{
    private readonly IPathsManager pathsManager; // Clase usada para pedir paths y validarlos
    private readonly string basePath; // Ruta de guardado/cargado

    private const string LeaderboardFolderName = "Leaderboards"; // SaveFolderName




    // Constructor
    public PersistenceXML(IPathsManager pathsManager, string basePath)
    {
        this.pathsManager = pathsManager;
        this.basePath = basePath;
    }

    // ---------------------------------------------------------
    // AVAILABLE LEADERBOARDS
    // ---------------------------------------------------------

    // If we import leaderboards without kahoots, we can still visualize them.
    public List<LeaderboardInfoDTO> GetAvailableLeaderboards()
    {
        List<LeaderboardInfoDTO> availableLeaderboards =
            new List<LeaderboardInfoDTO>();

        try
        {
            string folderPath = pathsManager.GetSaveFolderPath(
                basePath,
                LeaderboardFolderName
            );

            pathsManager.AssertDirectory(folderPath);

            string[] files = Directory.GetFiles(folderPath, "*.xml");

            Array.Sort(files, StringComparer.OrdinalIgnoreCase);

            foreach (string filePath in files)
            {
                string kahootId = Path.GetFileNameWithoutExtension(filePath);
                string kahootTitle = kahootId;

                try
                {
                    XmlSerializer serializer = new XmlSerializer(
                        typeof(LeaderboardDTO)
                    );

                    using (FileStream stream = new FileStream(
                        filePath,
                        FileMode.Open,
                        FileAccess.Read))
                    {
                        LeaderboardDTO metadata =
                            (LeaderboardDTO)serializer.Deserialize(stream);

                        if (metadata != null &&
                            !string.IsNullOrWhiteSpace(metadata.kahootTitle))
                        {
                            kahootTitle = metadata.kahootTitle;
                        }
                    }
                }
                catch (Exception exception)
                {
                    Debug.LogWarning(
                        $"[PersistenceXML] Could not retrieve leaderboard title: " +
                        $"{filePath}\n{exception.Message}"
                    );
                }

                LeaderboardInfoDTO info = new LeaderboardInfoDTO
                {
                    kahootId = kahootId,
                    kahootTitle = kahootTitle
                };

                availableLeaderboards.Add(info);
            }
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"[PersistenceXML] Failed to retrieve leaderboards: {exception}"
            );
        }

        return availableLeaderboards;
    }

    // ---------------------------------------------------------
    // LOAD KAHOOT
    // ---------------------------------------------------------

    /// <summary>
    /// Busca el archivo - Deserializa - Valida - Gestiona errores
    /// Casos cubiertos:
    /// XML inexistente
    /// XML correcto
    /// XML corrupto
    /// XML con datos inválidos
    /// Kahoot ID incorrecto dentro del XML
    /// Error de acceso/lectura
    /// Kahoot ID vacío
    /// </summary>
    /// <param name="kahootId"></param>
    /// <returns></returns>
    public LeaderboardDTO LoadLeaderboard(string kahootId)
    {
        LeaderboardDTO leaderboard = CreateEmptyLeaderboard(kahootId);

        if (pathsManager.IsValidFileName(kahootId))
        {
            try
            {
                string filePath = pathsManager.GetSaveFilePath(
                    basePath,
                    LeaderboardFolderName,
                    kahootId + ".xml"
                );

                if (pathsManager.AssertFile(filePath))
                {
                    XmlSerializer serializer = new XmlSerializer(
                        typeof(LeaderboardDTO)
                    );

                    using (FileStream stream = new FileStream(
                        filePath,
                        FileMode.Open,
                        FileAccess.Read))
                    {
                        leaderboard = (LeaderboardDTO)serializer.Deserialize(stream);
                    }

                    string validationError = ValidateLeaderboard(leaderboard);

                    if (string.IsNullOrEmpty(validationError))
                    {
                        if (leaderboard.kahootId == kahootId)
                        {
                            // Apply an alternative title for legacy XML files.
                            if (string.IsNullOrWhiteSpace(leaderboard.kahootTitle))
                            {
                                leaderboard.kahootTitle = kahootId;
                            }

                            Debug.Log(
                                $"[PersistenceXML] Leaderboard loaded successfully: {filePath}"
                            );
                        }
                        else
                        {
                            ReportError(
                                kahootId + ".xml",
                                "IDMismatch",
                                "The XML leaderboard does not belong to the requested Kahoot.",
                                $"Expected Kahoot ID: {kahootId}\n" +
                                $"Actual Kahoot ID: {leaderboard.kahootId}"
                            );

                            leaderboard = CreateEmptyLeaderboard(kahootId);
                        }
                    }
                    else
                    {
                        ReportError(
                            kahootId + ".xml",
                            "InvalidData",
                            "The XML leaderboard contains invalid data.",
                            validationError
                        );

                        leaderboard = CreateEmptyLeaderboard(kahootId);
                    }
                }
                else
                {
                    Debug.Log(
                        $"[PersistenceXML] Leaderboard does not exist yet: {filePath}"
                    );
                }
            }
            catch (Exception exception)
            {
                ReportError(
                    kahootId + ".xml",
                    "ReadError",
                    "The XML leaderboard could not be read or deserialized.",
                    exception.Message
                );

                leaderboard = CreateEmptyLeaderboard(kahootId);
            }
        }
        else
        {
            ReportError(
                kahootId,
                "InvalidID",
                "The XML leaderboard could not be loaded because the Kahoot ID is invalid.",
                $"Received Kahoot ID: {kahootId ?? "null"}"
            );

            Debug.LogWarning(
                "[PersistenceXML] Cannot load leaderboard. The Kahoot ID is invalid."
            );
        }

        return leaderboard;
    }

    // ---------------------------------------------------------
    // SAVE KAHOOT
    // ---------------------------------------------------------

    /// <summary>
    /// Valida - Crea la carpeta - Serializa - Escribe o sobrescribe
    /// </summary>
    /// <param name="leaderboard"></param>
    /// <returns></returns>
    public bool SaveLeaderboard(LeaderboardDTO leaderboard)
    {
        bool saved = false;

        // Alternative title
        if (leaderboard != null && string.IsNullOrWhiteSpace(leaderboard.kahootTitle))
        {
            leaderboard.kahootTitle = leaderboard.kahootId;
        }

        string validationError = ValidateLeaderboard(leaderboard);

        if (string.IsNullOrEmpty(validationError))
        {
            try
            {
                string folderPath = pathsManager.GetSaveFolderPath(
                    basePath,
                    LeaderboardFolderName
                );

                pathsManager.AssertDirectory(folderPath);

                string filePath = pathsManager.GetSaveFilePath(
                    basePath,
                    LeaderboardFolderName,
                    leaderboard.kahootId + ".xml"
                );

                XmlSerializer serializer = new XmlSerializer(
                    typeof(LeaderboardDTO)
                );

                using (FileStream stream = new FileStream(
                    filePath,
                    FileMode.Create,
                    FileAccess.Write))
                {
                    serializer.Serialize(stream, leaderboard);
                }

                Debug.Log(
                    $"[PersistenceXML] Leaderboard saved successfully: {filePath}"
                );

                saved = true;
            }
            catch (Exception exception)
            {
                ReportError(
                    leaderboard.kahootId + ".xml",
                    "WriteError",
                    "The XML leaderboard could not be saved.",
                    exception.Message
                );
            }
        }
        else
        {
            ReportError(
                leaderboard != null
                    ? leaderboard.kahootId + ".xml"
                    : "Unknown",
                "ValidationError",
                "The XML leaderboard failed data validation.",
                validationError
            );

            Debug.LogWarning(
                "[PersistenceXML] Leaderboard could not be saved: " +
                validationError
            );
        }

        return saved;
    }

    // ---------------------------------------------------------
    // UTILITY
    // ---------------------------------------------------------

    /// <summary>
    /// Centraliza la creación de un objeto
    /// </summary>
    /// <param name="kahootId"></param>
    /// <returns></returns>
    private LeaderboardDTO CreateEmptyLeaderboard(string kahootId)
    {
        LeaderboardDTO leaderboard = new LeaderboardDTO
        {
            kahootId = kahootId,
            kahootTitle = kahootId,
            entries = new List<LeaderboardEntryDTO>()
        };

        return leaderboard;
    }

    // ---------------------------------------------------------
    // DATA VALIDATION
    // ---------------------------------------------------------

    /// <summary>
    /// Validates the leaderboard
    /// </summary>
    /// <param name="leaderboard"></param>
    /// <returns></returns>
    private string ValidateLeaderboard(LeaderboardDTO leaderboard)
    {
        string validationError = string.Empty;

        if (leaderboard == null)
        {
            validationError = "The leaderboard data is null.";
        }
        else if (!pathsManager.IsValidFileName(leaderboard.kahootId))
        {
            validationError = "The leaderboard Kahoot ID is invalid.";
        }
        else if (leaderboard.entries == null)
        {
            validationError = "The leaderboard entries list is null.";
        }
        else
        {
            for (int i = 0;
                 i < leaderboard.entries.Count &&
                 string.IsNullOrEmpty(validationError);
                 i++)
            {
                LeaderboardEntryDTO entry = leaderboard.entries[i];

                if (entry == null)
                {
                    validationError = $"Leaderboard entry {i + 1} is null.";
                }
                else if (string.IsNullOrWhiteSpace(entry.playerName))
                {
                    validationError = $"Leaderboard entry {i + 1} has no player name.";
                }
                else if (entry.score < 0)
                {
                    validationError = $"Leaderboard entry {i + 1} has a negative score.";
                }
                else if (entry.completionTime <= 0f ||
                         float.IsNaN(entry.completionTime) ||
                         float.IsInfinity(entry.completionTime))
                {
                    validationError = $"Leaderboard entry {i + 1} has an invalid completion time.";
                }
            }
        }

        return validationError;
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
            system = "XML",
            fileName = fileName,
            errorType = errorType,
            description = description,
            exceptionMessage = exceptionMessage
        };

        try
        {
            bool generated = KahootPersistance.Instance.TXT.GenerateReport(report);
            
            if (!generated)
            {
                Debug.LogError(
                    "[PersistenceXML] The error report could not be generated."
                );
            }
        }
        catch (Exception exception)
        {
            // Reporting must not interrupt the leaderboard loading process.
            Debug.LogError(
                "[PersistenceXML] Could not access the report system.\n" +
                exception
            );
        }
    }
}