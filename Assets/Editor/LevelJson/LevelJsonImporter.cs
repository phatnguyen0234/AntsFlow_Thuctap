using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class LevelJsonImporter
{
    [MenuItem("Tools/Ants Flow/Import Level JSON")]
    private static void ImportLevelJsonFromMenu()
    {
        string defaultFolder = Path.Combine(
            Application.dataPath,
            "Data",
            "LevelJson"
        );

        if (!Directory.Exists(defaultFolder))
        {
            defaultFolder = Application.dataPath;
        }

        string selectedPath =
            EditorUtility.OpenFilePanel(
                "Import Ants Flow Level JSON",
                defaultFolder,
                "json"
            );

        // Người dùng đóng cửa sổ mà không chọn file.
        if (string.IsNullOrWhiteSpace(selectedPath))
        {
            return;
        }

        bool success = TryImportFromAbsolutePath(
            selectedPath,
            out LevelData importedLevel
        );

        if (!success)
        {
            return;
        }

        Debug.Log(
            $"Level JSON import completed: " +
            $"{importedLevel.levelId}",
            importedLevel
        );

        Selection.activeObject = importedLevel;
        EditorGUIUtility.PingObject(importedLevel);
    }

    /// <summary>
    /// Import một file JSON bằng đường dẫn tuyệt đối.
    /// Hàm public để bước auto-import có thể tái sử dụng.
    /// </summary>
    public static bool TryImportFromAbsolutePath(
        string absolutePath,
        out LevelData importedLevel)
    {
        importedLevel = null;

        if (string.IsNullOrWhiteSpace(absolutePath))
        {
            Debug.LogError(
                "Cannot import level: file path is empty."
            );

            return false;
        }

        try
        {
            absolutePath =
                Path.GetFullPath(absolutePath);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"Invalid JSON file path: " +
                $"{exception.Message}"
            );

            return false;
        }

        if (!File.Exists(absolutePath))
        {
            Debug.LogError(
                $"JSON file does not exist: {absolutePath}"
            );

            return false;
        }

        if (!string.Equals(
                Path.GetExtension(absolutePath),
                ".json",
                StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogError(
                $"Selected file is not a JSON file: " +
                $"{absolutePath}"
            );

            return false;
        }

        string jsonText;

        // Giai đoạn 1: đọc file
        try
        {
            jsonText = File.ReadAllText(absolutePath);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"Could not read JSON file " +
                $"'{absolutePath}':\n" +
                exception.Message
            );

            return false;
        }

        if (string.IsNullOrWhiteSpace(jsonText))
        {
            Debug.LogError(
                $"JSON file is empty: {absolutePath}"
            );

            return false;
        }

        LevelFileDto dto;

        // Giai đoạn 2: JSON → DTO
        try
        {
            dto = JsonUtility.FromJson<LevelFileDto>(
                jsonText
            );
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"JSON syntax error in " +
                $"'{absolutePath}':\n" +
                exception.Message
            );

            return false;
        }

        // Giai đoạn 3: validate DTO
        LevelValidationResult validation;

        try
        {
            validation =
                LevelJsonValidator.Validate(dto);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"Validator encountered an unexpected error " +
                $"while checking '{absolutePath}':\n" +
                exception
            );

            return false;
        }

        LogValidationWarnings(
            validation,
            absolutePath
        );

        if (!validation.IsValid)
        {
            LogValidationErrors(
                validation,
                absolutePath
            );

            Debug.LogError(
                $"Level import rejected. " +
                $"Existing LevelData asset was not changed.\n" +
                $"File: {absolutePath}"
            );

            return false;
        }

        LevelDefinition definition;

        // Giai đoạn 4: DTO → LevelDefinition
        try
        {
            definition =
                LevelJsonConverter.Convert(dto);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"Could not convert validated JSON " +
                $"'{absolutePath}':\n" +
                exception
            );

            return false;
        }

        // Giai đoạn 5: LevelDefinition → LevelData.asset
        try
        {
            importedLevel =
                LevelDataAssetWriter.CreateOrUpdate(
                    definition
                );
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"Could not create or update LevelData.asset " +
                $"from '{absolutePath}':\n" +
                exception
            );

            importedLevel = null;
            return false;
        }

        // Bước 13 sau này sẽ đặt ở đây:
        //
        // LevelCatalogUpdater.AddOrUpdate(importedLevel);

        return true;
    }

    private static void LogValidationErrors(
        LevelValidationResult validation,
        string filePath)
    {
        for (int i = 0;
             i < validation.errors.Count;
             i++)
        {
            Debug.LogError(
                $"[{Path.GetFileName(filePath)}] " +
                validation.errors[i]
            );
        }
    }

    private static void LogValidationWarnings(
        LevelValidationResult validation,
        string filePath)
    {
        for (int i = 0;
             i < validation.warnings.Count;
             i++)
        {
            Debug.LogWarning(
                $"[{Path.GetFileName(filePath)}] " +
                validation.warnings[i]
            );
        }
    }
}