using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class LevelDataAssetWriter
{
    private const string OutputFolder =
        "Assets/Data";

    /// <summary>
    /// Tạo mới hoặc cập nhật LevelData.asset theo levelId.
    /// Chỉ gọi sau khi JSON đã validate và convert thành công.
    /// </summary>
    public static LevelData CreateOrUpdate(
        LevelDefinition definition)
    {
        ValidateDefinition(definition);
        EnsureAssetFolderExists(OutputFolder);

        // Chuẩn bị toàn bộ dữ liệu trước khi chạm vào asset cũ.
        // Nếu clone xảy ra lỗi thì asset cũ vẫn chưa bị thay đổi.
        List<Vector2Int> waitingSlots =
            new List<Vector2Int>(
                definition.waitingSlots
            );

        List<Vector2Int> lanePositions =
            new List<Vector2Int>(
                definition.lanePositions
            );

        List<MapCellData> mapCells =
            CloneMapCells(definition.mapCells);

        List<QueueCardData> queueCards =
            CloneQueueCards(definition.queueCards);

        string assetPath =
            $"{OutputFolder}/{definition.levelId}.asset";

        UnityEngine.Object existingObject =
            AssetDatabase.LoadMainAssetAtPath(assetPath);

        LevelData target;
        bool isNewAsset;

        if (existingObject == null)
        {
            isNewAsset = true;

            target =
                ScriptableObject.CreateInstance<LevelData>();

            target.name = definition.levelId;

            ApplyDefinition(
                target,
                definition,
                waitingSlots,
                lanePositions,
                mapCells,
                queueCards
            );

            AssetDatabase.CreateAsset(
                target,
                assetPath
            );
        }
        else if (existingObject is LevelData existingLevel)
        {
            isNewAsset = false;
            target = existingLevel;

            Undo.RecordObject(
                target,
                "Import Level JSON"
            );

            ApplyDefinition(
                target,
                definition,
                waitingSlots,
                lanePositions,
                mapCells,
                queueCards
            );
        }
        else
        {
            throw new InvalidOperationException(
                $"Asset path '{assetPath}' is already occupied " +
                $"by {existingObject.GetType().Name}, " +
                "not LevelData."
            );
        }

        EditorUtility.SetDirty(target);
        AssetDatabase.SaveAssets();

        Selection.activeObject = target;
        EditorGUIUtility.PingObject(target);

        Debug.Log(
            isNewAsset
                ? $"Created level asset: {assetPath}"
                : $"Updated level asset: {assetPath}",
            target
        );

        return target;
    }

    private static void ApplyDefinition(
        LevelData target,
        LevelDefinition definition,
        List<Vector2Int> waitingSlots,
        List<Vector2Int> lanePositions,
        List<MapCellData> mapCells,
        List<QueueCardData> queueCards)
    {
        target.name = definition.levelId;

        target.levelId = definition.levelId;
        target.levelOrder = definition.order;

        target.gridWidth = definition.gridWidth;
        target.gridHeight = definition.gridHeight;
        target.cellSize = definition.cellSize;

        target.mapOriginGridPosition =
            definition.mapOrigin;

        target.holeGridPosition =
            definition.hole;

        target.waitingSlotGridPositions =
            waitingSlots;

        target.queueLaneGridPositions =
            lanePositions;

        target.mapCells =
            mapCells;

        target.queueCards =
            queueCards;

        target.mapPattern =
            definition.mapPattern ?? string.Empty;
    }

    private static List<MapCellData> CloneMapCells(
        List<MapCellData> source)
    {
        if (source == null)
        {
            throw new InvalidOperationException(
                "LevelDefinition.mapCells is null."
            );
        }

        List<MapCellData> result =
            new List<MapCellData>(source.Count);

        for (int i = 0; i < source.Count; i++)
        {
            MapCellData cell = source[i];

            if (cell == null)
            {
                throw new InvalidOperationException(
                    $"LevelDefinition.mapCells[{i}] is null."
                );
            }

            result.Add(new MapCellData
            {
                x = cell.x,
                y = cell.y,
                color = cell.color
            });
        }

        return result;
    }

    private static List<QueueCardData> CloneQueueCards(
        List<QueueCardData> source)
    {
        if (source == null)
        {
            throw new InvalidOperationException(
                "LevelDefinition.queueCards is null."
            );
        }

        List<QueueCardData> result =
            new List<QueueCardData>(source.Count);

        for (int i = 0; i < source.Count; i++)
        {
            QueueCardData card = source[i];

            if (card == null)
            {
                throw new InvalidOperationException(
                    $"LevelDefinition.queueCards[{i}] is null."
                );
            }

            result.Add(new QueueCardData
            {
                color = card.color,
                antCount = card.antCount,
                laneIndex = card.laneIndex
            });
        }

        return result;
    }

    private static void ValidateDefinition(
        LevelDefinition definition)
    {
        if (definition == null)
        {
            throw new ArgumentNullException(
                nameof(definition)
            );
        }

        if (!IsSafeLevelId(definition.levelId))
        {
            throw new InvalidOperationException(
                $"Unsafe levelId '{definition.levelId}'."
            );
        }

        if (definition.order <= 0)
        {
            throw new InvalidOperationException(
                "LevelDefinition.order must be greater than 0."
            );
        }

        if (definition.gridWidth <= 0 ||
            definition.gridHeight <= 0)
        {
            throw new InvalidOperationException(
                "LevelDefinition grid size must be greater than 0."
            );
        }

        if (definition.cellSize <= 0f ||
            float.IsNaN(definition.cellSize) ||
            float.IsInfinity(definition.cellSize))
        {
            throw new InvalidOperationException(
                "LevelDefinition.cellSize must be greater than 0."
            );
        }

        if (definition.waitingSlots == null)
        {
            throw new InvalidOperationException(
                "LevelDefinition.waitingSlots is null."
            );
        }

        if (definition.lanePositions == null)
        {
            throw new InvalidOperationException(
                "LevelDefinition.lanePositions is null."
            );
        }

        if (definition.mapCells == null)
        {
            throw new InvalidOperationException(
                "LevelDefinition.mapCells is null."
            );
        }

        if (definition.queueCards == null)
        {
            throw new InvalidOperationException(
                "LevelDefinition.queueCards is null."
            );
        }
    }

    private static bool IsSafeLevelId(
        string levelId)
    {
        if (string.IsNullOrWhiteSpace(levelId))
        {
            return false;
        }

        for (int i = 0; i < levelId.Length; i++)
        {
            char c = levelId[i];

            bool isLowercase =
                c >= 'a' && c <= 'z';

            bool isUppercase =
                c >= 'A' && c <= 'Z';

            bool isDigit =
                c >= '0' && c <= '9';

            bool isAllowedSymbol =
                c == '-' || c == '_';

            if (!isLowercase &&
                !isUppercase &&
                !isDigit &&
                !isAllowedSymbol)
            {
                return false;
            }
        }

        return true;
    }

    private static void EnsureAssetFolderExists(
        string folderPath)
    {
        string[] parts =
            folderPath.Split('/');

        if (parts.Length == 0 ||
            parts[0] != "Assets")
        {
            throw new InvalidOperationException(
                $"Asset folder must start with 'Assets': " +
                folderPath
            );
        }

        string currentPath = "Assets";

        for (int i = 1; i < parts.Length; i++)
        {
            string nextPath =
                $"{currentPath}/{parts[i]}";

            if (!AssetDatabase.IsValidFolder(nextPath))
            {
                string guid =
                    AssetDatabase.CreateFolder(
                        currentPath,
                        parts[i]
                    );

                if (string.IsNullOrEmpty(guid))
                {
                    throw new InvalidOperationException(
                        $"Could not create folder '{nextPath}'."
                    );
                }
            }

            currentPath = nextPath;
        }
    }
}