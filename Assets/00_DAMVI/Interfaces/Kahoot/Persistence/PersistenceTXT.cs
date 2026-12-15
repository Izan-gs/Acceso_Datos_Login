using System;
using System.IO;
using System.Globalization;
using UnityEngine;

/// <summary>
/// Generar informes TXT
/// Obtener el listado de informes existentes
/// Leer el contenido de un informe seleccionado
/// 
/// Si no se puede crear la carpeta, el error se captura
/// Si no se puede escribir el archivo, el error se captura
/// Si no se puede listar o leer un informe, también se captura
/// </summary>
public class PersistenceTXT
{
    private readonly IPathsManager _pathsManager;
    private readonly string basePath;

    private const string ReportsFolderName = "Reports";




    // Constructor
    public PersistenceTXT(IPathsManager pathsManager, string basePath)
    {
        this._pathsManager = pathsManager;
        this.basePath = basePath;
    }

    // ---------------------------------------------------------
    // REPORT GENERATION
    // ---------------------------------------------------------

    // Returns true only if file was generated correctly
    public bool GenerateReport(PersistenceReportDTO report)
    {
        bool generated = false;

        try
        {
            if (report != null)
            {
                DateTime currentDateTime = DateTime.Now;

                report.dateTime = currentDateTime.ToString(
                    "dd/MM/yyyy HH:mm:ss",
                    CultureInfo.InvariantCulture
                );

                string timestamp = currentDateTime.ToString(
                    "yyyyMMdd_HHmmss_fff",
                    CultureInfo.InvariantCulture
                );

                string folderPath = _pathsManager.GetSaveFolderPath(
                    basePath,
                    ReportsFolderName
                );

                _pathsManager.AssertDirectory(folderPath);

                string systemName = string.IsNullOrWhiteSpace(report.system)
                    ? "Unknown"
                    : report.system;

                string fileName = $"Report_{systemName}_{timestamp}.txt";
                string filePath = Path.Combine(folderPath, fileName);

                string reportContent =
                    "KAHOOT APPLICATION - ERROR REPORT\n" +
                    "----------------------------------\n\n" +
                    $"Date and time: {report.dateTime}\n" +
                    $"System: {report.system}\n" +
                    $"File: {report.fileName}\n" +
                    $"Error type: {report.errorType}\n\n" +
                    "Description:\n" +
                    $"{report.description}\n\n" +
                    "Exception details:\n" +
                    $"{report.exceptionMessage}\n";

                File.WriteAllText(filePath, reportContent);

                Debug.Log($"Error report generated: {filePath}");

                generated = true;

                // Event
                if (KahootEvents.Instance != null)
                {
                    KahootEvents.Instance.NotifyReportCreated();
                }
            }
            else
            {
                Debug.LogError(
                    "[PersistenceTXT] Cannot generate report. The report DTO is null."
                );
            }
        }
        catch (Exception exception)
        {
            // Do not attempt to generate another report here.
            Debug.LogError(
                "[PersistenceTXT] Failed to generate an error report.\n" +
                $"Base path: {basePath}\n" +
                $"Reason: {exception}"
            );
        }

        return generated;
    }

    // ---------------------------------------------------------
    // REPORT LIST
    // ---------------------------------------------------------

    public string[] GetReports()
    {
        string[] reports = Array.Empty<string>();

        try
        {
            string folderPath = _pathsManager.GetSaveFolderPath(
                basePath,
                ReportsFolderName
            );

            _pathsManager.AssertDirectory(folderPath);

            reports = Directory.GetFiles(folderPath, "*.txt");

            Array.Sort(reports, StringComparer.OrdinalIgnoreCase);
            Array.Reverse(reports);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"[PersistenceTXT] Failed to retrieve reports: {exception}"
            );
        }

        return reports;
    }

    // ---------------------------------------------------------
    // REPORT READING
    // ---------------------------------------------------------

    public string ReadReport(string filePath)
    {
        string content = string.Empty;

        try
        {
            if (!string.IsNullOrWhiteSpace(filePath) &&
                _pathsManager.AssertFile(filePath))
            {
                content = File.ReadAllText(filePath);
            }
            else
            {
                Debug.LogWarning(
                    $"[PersistenceTXT] Report not found: {filePath}"
                );
            }
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"[PersistenceTXT] Failed to read report: {exception}"
            );
        }

        return content;
    }
}
