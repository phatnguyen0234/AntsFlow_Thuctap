using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public sealed class LevelJsonAutoImporter :
    AssetPostprocessor
{
    private const string JsonInputFolder =
        "Assets/Data/LevelJson/";

    private static readonly HashSet<string>
        PendingJsonPaths =
            new HashSet<string>(
                StringComparer.OrdinalIgnoreCase
            );

    private static bool processScheduled;

    private static void OnPostprocessAllAssets(
        string[] importedAssets,
        string[] deletedAssets,
        string[] movedAssets,
        string[] movedFromAssetPaths)
    {
        QueueJsonFiles(importedAssets);
        QueueJsonFiles(movedAssets);

        LogDeletedJsonFiles(deletedAssets);

        if (PendingJsonPaths.Count == 0 ||
            processScheduled)
        {
            return;
        }

        processScheduled = true;

        // Chờ Unity hoàn tất import file JSON hiện tại
        // rồi mới tạo/update LevelData.asset.
        EditorApplication.delayCall +=
            ProcessPendingJsonFiles;
    }

    private static void QueueJsonFiles(
        string[] assetPaths)
    {
        if (assetPaths == null)
        {
            return;
        }

        for (int i = 0;
             i < assetPaths.Length;
             i++)
        {
            string assetPath = assetPaths[i];

            if (!IsLevelJsonPath(assetPath))
            {
                continue;
            }

            PendingJsonPaths.Add(assetPath);
        }
    }

    private static void ProcessPendingJsonFiles()
    {
        processScheduled = false;

        if (PendingJsonPaths.Count == 0)
        {
            return;
        }

        // Copy trước rồi clear để callback mới vẫn
        // có thể thêm file vào lượt xử lý tiếp theo.
        List<string> pathsToProcess =
            new List<string>(PendingJsonPaths);

        PendingJsonPaths.Clear();

        for (int i = 0;
             i < pathsToProcess.Count;
             i++)
        {
            string assetPath =
                pathsToProcess[i];

            string absolutePath =
                AssetPathToAbsolutePath(assetPath);

            if (!File.Exists(absolutePath))
            {
                Debug.LogWarning(
                    $"Skipped level JSON because file no longer " +
                    $"exists: {assetPath}"
                );

                continue;
            }

            bool success =
                LevelJsonImporter
                    .TryImportFromAbsolutePath(
                        absolutePath,
                        out LevelData importedLevel
                    );

            if (success)
            {
                Debug.Log(
                    $"Auto-imported level JSON: " +
                    $"{assetPath} → " +
                    $"Assets/Data/{importedLevel.levelId}.asset",
                    importedLevel
                );
            }
        }

        // Nếu có JSON mới được thêm trong lúc đang xử lý,
        // lên lịch thêm một lượt.
        if (PendingJsonPaths.Count > 0 &&
            !processScheduled)
        {
            processScheduled = true;

            EditorApplication.delayCall +=
                ProcessPendingJsonFiles;
        }
    }

    private static void LogDeletedJsonFiles(
        string[] deletedAssets)
    {
        if (deletedAssets == null)
        {
            return;
        }

        for (int i = 0;
             i < deletedAssets.Length;
             i++)
        {
            string deletedPath =
                deletedAssets[i];

            if (!IsLevelJsonPath(deletedPath))
            {
                continue;
            }

            Debug.LogWarning(
                $"Level JSON was deleted: {deletedPath}. " +
                "Its generated LevelData.asset was not deleted."
            );
        }
    }

    private static bool IsLevelJsonPath(
        string assetPath)
    {
        if (string.IsNullOrWhiteSpace(assetPath))
        {
            return false;
        }

        bool isInsideInputFolder =
            assetPath.StartsWith(
                JsonInputFolder,
                StringComparison.OrdinalIgnoreCase
            );

        bool isJson =
            assetPath.EndsWith(
                ".json",
                StringComparison.OrdinalIgnoreCase
            );

        return isInsideInputFolder && isJson;
    }

    private static string AssetPathToAbsolutePath(
        string assetPath)
    {
        string projectRoot =
            Directory.GetParent(
                Application.dataPath
            ).FullName;

        return Path.GetFullPath(
            Path.Combine(
                projectRoot,
                assetPath
            )
        );
    }
}