using System;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// Paths, Validators and Unique ID
/// </summary>
public class PathsManagerNonStatic : IPathsManager
{
    // ---------------------------------------------------------
    // PATHS
    // ---------------------------------------------------------

    public string GetSaveFolderPath(string basePath, string saveFolderName)
    {
        return Path.Combine(basePath, saveFolderName);
    }

    public string GetSaveFilePath(string basePath, string saveFolderName, string saveFileName)
    {
        return Path.Combine(GetSaveFolderPath(basePath, saveFolderName), saveFileName);
    }

    // ---------------------------------------------------------
    // VALIDATORS
    // ---------------------------------------------------------

    public void AssertDirectory(string path)
    {
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
            Debug.Log($"Directory created: {path}");
        }
    }

    public bool AssertFile(string path)
    {
        return File.Exists(path);
    }

    public bool IsValidFileName(string fileName)
    {
        bool isValid = false;

        if (!string.IsNullOrWhiteSpace(fileName))
        {
            bool hasInvalidCharacters =
                fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0;

            bool hasPathSeparator =
                fileName.Contains("/") ||
                fileName.Contains("\\");

            bool isReservedName =
                fileName == "." ||
                fileName == "..";

            bool hasWindowsInvalidCharacters =
                fileName.IndexOfAny(
                    new char[] { '<', '>', ':', '"', '|', '?', '*' }
                ) >= 0;

            bool hasTrailingInvalidCharacter =
                fileName.EndsWith(" ") ||
                fileName.EndsWith(".");

            isValid = !hasInvalidCharacters &&
                      !hasPathSeparator &&
                      !isReservedName &&
                      !hasWindowsInvalidCharacters &&
                      !hasTrailingInvalidCharacter;
        }

        return isValid;
    }

    // ---------------------------------------------------------
    // UNIQUE ID GENERATION
    // ---------------------------------------------------------

    public string GenerateUniqueId(string baseName)
    {
        string safeBaseName = SanitizeFileName(baseName);

        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

        string uniqueSuffix = Guid.NewGuid().ToString("N").Substring(0, 8);

        string uniqueId = $"{safeBaseName}_{timestamp}_{uniqueSuffix}";

        return uniqueId;
    }

    private string SanitizeFileName(string fileName)
    {
        StringBuilder safeName = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(fileName))
        {
            foreach (char character in fileName.Trim())
            {
                if (char.IsLetterOrDigit(character) ||
                    character == '_' ||
                    character == '-')
                {
                    safeName.Append(character);
                }
                else if (char.IsWhiteSpace(character))
                {
                    safeName.Append('_');
                }
            }
        }

        string result = safeName.ToString().Trim('_', '-', ' ', '.');

        if (string.IsNullOrWhiteSpace(result))
        {
            result = "Kahoot";
        }

        // Prevent excessively long file names.
        if (result.Length > 40)
        {
            result = result.Substring(0, 40);
        }

        return result;
    }
}
