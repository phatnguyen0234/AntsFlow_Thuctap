using System;
using System.Collections.Generic;

public static class LevelJsonValidator
{
    private const int SupportedSchemaVersion = 1;
    private const int RequiredWaitingSlotCount = 5;
    private const int RequiredLaneCount = 3;
    private const int RequiredVisibleCardCount = 3;

    public static LevelValidationResult Validate(LevelFileDto dto)
    {
        LevelValidationResult result =
            new LevelValidationResult();

        if (dto == null)
        {
            result.AddError("JSON root is null.");
            return result;
        }

        ValidateRoot(dto, result);

        if (dto.grid != null)
        {
            ValidateGrid(dto.grid, result);
        }

        Dictionary<AntColor, long> mapColorCounts =
            CreateEmptyColorCounts();

        Dictionary<AntColor, long> queueColorCounts =
            CreateEmptyColorCounts();

        bool mapCanBeCounted = false;
        bool queueCanBeCounted = false;

        if (dto.map != null)
        {
            mapCanBeCounted = ValidateMap(
                dto.map,
                dto.grid,
                mapColorCounts,
                result
            );
        }

        HashSet<string> occupiedLayoutPositions =
            new HashSet<string>();

        if (dto.layout != null)
        {
            occupiedLayoutPositions = ValidateLayout(
                dto.layout,
                dto.grid,
                result
            );
        }

        if (dto.queue != null)
        {
            queueCanBeCounted = ValidateQueue(
                dto.queue,
                dto.grid,
                occupiedLayoutPositions,
                queueColorCounts,
                result
            );
        }

        if (mapCanBeCounted && queueCanBeCounted)
        {
            ValidateMapAndQueueColorCounts(
                mapColorCounts,
                queueColorCounts,
                result
            );
        }

        return result;
    }

    private static void ValidateRoot(
        LevelFileDto dto,
        LevelValidationResult result)
    {
        if (dto.schemaVersion != SupportedSchemaVersion)
        {
            result.AddError(
                $"schemaVersion must be {SupportedSchemaVersion}, " +
                $"but received {dto.schemaVersion}."
            );
        }

        if (string.IsNullOrWhiteSpace(dto.levelId))
        {
            result.AddError("levelId must not be empty.");
        }
        else if (!IsValidLevelId(dto.levelId))
        {
            result.AddError(
                "levelId may only contain a-z, A-Z, 0-9, '-' and '_'."
            );
        }

        if (dto.order <= 0)
        {
            result.AddError("order must be greater than 0.");
        }

        if (dto.grid == null)
        {
            result.AddError("grid is required.");
        }

        if (dto.map == null)
        {
            result.AddError("map is required.");
        }

        if (dto.layout == null)
        {
            result.AddError("layout is required.");
        }

        if (dto.queue == null)
        {
            result.AddError("queue is required.");
        }
    }

    private static void ValidateGrid(
        LevelGridDto grid,
        LevelValidationResult result)
    {
        if (grid.width <= 0)
        {
            result.AddError("grid.width must be greater than 0.");
        }

        if (grid.height <= 0)
        {
            result.AddError("grid.height must be greater than 0.");
        }

        if (grid.cellSize <= 0f ||
            float.IsNaN(grid.cellSize) ||
            float.IsInfinity(grid.cellSize))
        {
            result.AddError(
                "grid.cellSize must be a finite number greater than 0."
            );
        }
    }

    private static bool ValidateMap(
        LevelMapDto map,
        LevelGridDto grid,
        Dictionary<AntColor, long> colorCounts,
        LevelValidationResult result)
    {
        bool structureIsValid = true;

        if (map.origin == null)
        {
            result.AddError("map.origin is required.");
            structureIsValid = false;
        }
        else
        {
            if (map.origin.x < 0)
            {
                result.AddError("map.origin.x must not be negative.");
            }

            if (map.origin.y < 0)
            {
                result.AddError("map.origin.y must not be negative.");
            }
        }

        if (map.rowsTopToBottom == null)
        {
            result.AddError(
                "map.rowsTopToBottom is required."
            );

            return false;
        }

        if (map.rowsTopToBottom.Count == 0)
        {
            result.AddError(
                "map.rowsTopToBottom must contain at least one row."
            );

            return false;
        }

        int expectedWidth = -1;
        long blockCount = 0;

        for (int rowIndex = 0;
             rowIndex < map.rowsTopToBottom.Count;
             rowIndex++)
        {
            string row = map.rowsTopToBottom[rowIndex];

            if (row == null)
            {
                result.AddError(
                    $"map.rowsTopToBottom[{rowIndex}] must not be null."
                );

                structureIsValid = false;
                continue;
            }

            if (expectedWidth < 0)
            {
                expectedWidth = row.Length;
            }
            else if (row.Length != expectedWidth)
            {
                result.AddError(
                    $"map.rowsTopToBottom[{rowIndex}] has width " +
                    $"{row.Length}, expected {expectedWidth}."
                );

                structureIsValid = false;
            }

            for (int x = 0; x < row.Length; x++)
            {
                char token = row[x];

                if (token == '.')
                {
                    continue;
                }

                if (!MapColorTokenUtility.TryGetColorFromToken(
                        token,
                        out AntColor color))
                {
                    result.AddError(
                        $"map.rowsTopToBottom[{rowIndex}][{x}] " +
                        $"contains invalid token '{token}'."
                    );

                    structureIsValid = false;
                    continue;
                }

                AddColorCount(colorCounts, color, 1);
                blockCount++;
            }
        }

        if (expectedWidth <= 0)
        {
            result.AddError(
                "Map rows must contain at least one column."
            );

            structureIsValid = false;
        }

        if (blockCount == 0)
        {
            result.AddError(
                "Map must contain at least one colored block."
            );

            structureIsValid = false;
        }

        bool gridCanCheckBounds =
            grid != null &&
            grid.width > 0 &&
            grid.height > 0;

        if (structureIsValid &&
            gridCanCheckBounds &&
            map.origin != null)
        {
            long rightExclusive =
                (long)map.origin.x + expectedWidth;

            long topExclusive =
                (long)map.origin.y +
                map.rowsTopToBottom.Count;

            if (rightExclusive > grid.width)
            {
                result.AddError(
                    "Map exceeds grid width after applying map.origin."
                );
            }

            if (topExclusive > grid.height)
            {
                result.AddError(
                    "Map exceeds grid height after applying map.origin."
                );
            }
        }

        return structureIsValid;
    }

    private static HashSet<string> ValidateLayout(
        LevelLayoutDto layout,
        LevelGridDto grid,
        LevelValidationResult result)
    {
        HashSet<string> occupiedPositions =
            new HashSet<string>();

        if (layout.hole == null)
        {
            result.AddError("layout.hole is required.");
        }
        else
        {
            ValidateAbsolutePosition(
                layout.hole,
                "layout.hole",
                grid,
                result
            );

            occupiedPositions.Add(
                GetPositionKey(layout.hole)
            );
        }

        if (layout.waitingSlots == null)
        {
            result.AddError(
                "layout.waitingSlots is required."
            );

            return occupiedPositions;
        }

        if (layout.waitingSlots.Count !=
            RequiredWaitingSlotCount)
        {
            result.AddError(
                $"layout.waitingSlots must contain exactly " +
                $"{RequiredWaitingSlotCount} positions, but received " +
                $"{layout.waitingSlots.Count}."
            );
        }

        for (int i = 0;
             i < layout.waitingSlots.Count;
             i++)
        {
            GridPositionDto position =
                layout.waitingSlots[i];

            string path =
                $"layout.waitingSlots[{i}]";

            if (position == null)
            {
                result.AddError($"{path} must not be null.");
                continue;
            }

            ValidateAbsolutePosition(
                position,
                path,
                grid,
                result
            );

            string positionKey =
                GetPositionKey(position);

            if (!occupiedPositions.Add(positionKey))
            {
                result.AddError(
                    $"{path} overlaps another layout position " +
                    $"at ({position.x}, {position.y})."
                );
            }
        }

        return occupiedPositions;
    }

    private static bool ValidateQueue(
        LevelQueueDto queue,
        LevelGridDto grid,
        HashSet<string> occupiedLayoutPositions,
        Dictionary<AntColor, long> colorCounts,
        LevelValidationResult result)
    {
        bool queueCanBeCounted = true;

        if (queue.visibleCardsPerLane !=
            RequiredVisibleCardCount)
        {
            result.AddError(
                $"queue.visibleCardsPerLane must be " +
                $"{RequiredVisibleCardCount}, but received " +
                $"{queue.visibleCardsPerLane}."
            );
        }

        if (!queue.onlyFrontCardClickable)
        {
            result.AddError(
                "queue.onlyFrontCardClickable must be true."
            );
        }

        if (queue.lanes == null)
        {
            result.AddError("queue.lanes is required.");
            return false;
        }

        if (queue.lanes.Count != RequiredLaneCount)
        {
            result.AddError(
                $"queue.lanes must contain exactly " +
                $"{RequiredLaneCount} lanes, but received " +
                $"{queue.lanes.Count}."
            );

            queueCanBeCounted = false;
        }

        HashSet<int> laneIds =
            new HashSet<int>();

        HashSet<string> lanePositions =
            new HashSet<string>();

        for (int laneIndex = 0;
             laneIndex < queue.lanes.Count;
             laneIndex++)
        {
            QueueLaneDto lane =
                queue.lanes[laneIndex];

            string lanePath =
                $"queue.lanes[{laneIndex}]";

            if (lane == null)
            {
                result.AddError(
                    $"{lanePath} must not be null."
                );

                queueCanBeCounted = false;
                continue;
            }

            if (lane.id < 0 ||
                lane.id >= RequiredLaneCount)
            {
                result.AddError(
                    $"{lanePath}.id must be between 0 and " +
                    $"{RequiredLaneCount - 1}, but received {lane.id}."
                );

                queueCanBeCounted = false;
            }
            else if (!laneIds.Add(lane.id))
            {
                result.AddError(
                    $"{lanePath}.id duplicates lane id {lane.id}."
                );

                queueCanBeCounted = false;
            }

            if (lane.position == null)
            {
                result.AddError(
                    $"{lanePath}.position is required."
                );
            }
            else
            {
                ValidateAbsolutePosition(
                    lane.position,
                    $"{lanePath}.position",
                    grid,
                    result
                );

                string positionKey =
                    GetPositionKey(lane.position);

                if (!lanePositions.Add(positionKey))
                {
                    result.AddError(
                        $"{lanePath}.position overlaps another lane " +
                        $"at ({lane.position.x}, {lane.position.y})."
                    );
                }

                if (occupiedLayoutPositions.Contains(positionKey))
                {
                    result.AddError(
                        $"{lanePath}.position overlaps hole or " +
                        $"waiting slot at " +
                        $"({lane.position.x}, {lane.position.y})."
                    );
                }
            }

            if (lane.cards == null)
            {
                result.AddError(
                    $"{lanePath}.cards is required."
                );

                queueCanBeCounted = false;
                continue;
            }

            if (lane.cards.Count == 0)
            {
                result.AddWarning(
                    $"{lanePath} contains no cards."
                );
            }

            for (int cardIndex = 0;
                 cardIndex < lane.cards.Count;
                 cardIndex++)
            {
                QueueCardDto card =
                    lane.cards[cardIndex];

                string cardPath =
                    $"{lanePath}.cards[{cardIndex}]";

                if (card == null)
                {
                    result.AddError(
                        $"{cardPath} must not be null."
                    );

                    queueCanBeCounted = false;
                    continue;
                }

                bool validColor = TryParseAntColor(
                    card.color,
                    out AntColor color
                );

                if (!validColor)
                {
                    result.AddError(
                        $"{cardPath}.color '{card.color}' " +
                        $"is not a valid AntColor."
                    );

                    queueCanBeCounted = false;
                }

                if (card.antCount <= 0)
                {
                    result.AddError(
                        $"{cardPath}.antCount must be greater than 0."
                    );

                    queueCanBeCounted = false;
                }

                if (validColor && card.antCount > 0)
                {
                    AddColorCount(
                        colorCounts,
                        color,
                        card.antCount
                    );
                }
            }
        }

        for (int requiredId = 0;
             requiredId < RequiredLaneCount;
             requiredId++)
        {
            if (!laneIds.Contains(requiredId))
            {
                result.AddError(
                    $"queue.lanes is missing lane id {requiredId}."
                );

                queueCanBeCounted = false;
            }
        }

        return queueCanBeCounted;
    }

    private static void ValidateMapAndQueueColorCounts(
        Dictionary<AntColor, long> mapColorCounts,
        Dictionary<AntColor, long> queueColorCounts,
        LevelValidationResult result)
    {
        foreach (AntColor color in
                 Enum.GetValues(typeof(AntColor)))
        {
            long mapCount = mapColorCounts[color];
            long queueCount = queueColorCounts[color];

            if (mapCount > 0 && queueCount == 0)
            {
                result.AddError(
                    $"Map contains {mapCount} {color} blocks, " +
                    $"but queue has no {color} card."
                );

                continue;
            }

            if (mapCount == 0 && queueCount > 0)
            {
                result.AddError(
                    $"Queue contains {queueCount} {color} ants, " +
                    $"but map has no {color} block."
                );

                continue;
            }

            if (mapCount != queueCount)
            {
                result.AddError(
                    $"{color} count mismatch: " +
                    $"map has {mapCount} blocks, " +
                    $"queue has {queueCount} ants."
                );
            }
        }
    }

    public static bool TryParseAntColor(
        string value,
        out AntColor color)
    {
        color = default;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        string normalized = value.Trim();

        // Không chấp nhận "0", "1"... dưới dạng màu.
        if (int.TryParse(normalized, out _))
        {
            return false;
        }

        bool parsed = Enum.TryParse(
            normalized,
            true,
            out color
        );

        return parsed &&
               Enum.IsDefined(typeof(AntColor), color);
    }

    private static void ValidateAbsolutePosition(
        GridPositionDto position,
        string path,
        LevelGridDto grid,
        LevelValidationResult result)
    {
        if (position.x < 0 || position.y < 0)
        {
            result.AddError(
                $"{path} must not contain negative coordinates. " +
                $"Received ({position.x}, {position.y})."
            );

            return;
        }

        if (grid == null ||
            grid.width <= 0 ||
            grid.height <= 0)
        {
            // Grid đã có lỗi riêng, không báo lỗi bounds dây chuyền.
            return;
        }

        if (position.x >= grid.width ||
            position.y >= grid.height)
        {
            result.AddError(
                $"{path} ({position.x}, {position.y}) is outside " +
                $"grid {grid.width}x{grid.height}."
            );
        }
    }

    private static bool IsValidLevelId(string levelId)
    {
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

    private static Dictionary<AntColor, long>
        CreateEmptyColorCounts()
    {
        Dictionary<AntColor, long> counts =
            new Dictionary<AntColor, long>();

        foreach (AntColor color in
                 Enum.GetValues(typeof(AntColor)))
        {
            counts[color] = 0;
        }

        return counts;
    }

    private static void AddColorCount(
        Dictionary<AntColor, long> counts,
        AntColor color,
        long amount)
    {
        counts[color] += amount;
    }

    private static string GetPositionKey(
        GridPositionDto position)
    {
        return $"{position.x}:{position.y}";
    }
}