using System;
using System.Collections.Generic;
using UnityEngine;

public static class LevelJsonConverter
{
    /// <summary>
    /// Chỉ gọi hàm này sau khi DTO đã validate thành công.
    /// </summary>
    public static LevelDefinition Convert(LevelFileDto dto)
    {
        if (dto == null)
        {
            throw new ArgumentNullException(nameof(dto));
        }

        LevelDefinition definition = new LevelDefinition
        {
            levelId = dto.levelId,
            order = dto.order,

            gridWidth = dto.grid.width,
            gridHeight = dto.grid.height,
            cellSize = dto.grid.cellSize,

            mapOrigin = ToVector2Int(dto.map.origin),
            hole = ToVector2Int(dto.layout.hole),

            waitingSlots = new List<Vector2Int>(),
            lanePositions = new List<Vector2Int>(),
            mapCells = new List<MapCellData>(),
            queueCards = new List<QueueCardData>()
        };

        ConvertMap(dto.map, definition);
        ConvertLayout(dto.layout, definition);
        ConvertQueue(dto.queue, definition);

        return definition;
    }

    private static void ConvertMap(
        LevelMapDto mapDto,
        LevelDefinition definition)
    {
        List<string> rows =
            mapDto.rowsTopToBottom;

        definition.mapPattern =
            string.Join("\n", rows);

        for (int rowIndex = 0;
             rowIndex < rows.Count;
             rowIndex++)
        {
            string row = rows[rowIndex];

            // JSON row 0 là hàng trên cùng.
            // Unity local Y = 0 là hàng dưới cùng.
            int localY =
                rows.Count - 1 - rowIndex;

            for (int x = 0;
                 x < row.Length;
                 x++)
            {
                char token = row[x];

                if (token == '.')
                {
                    continue;
                }

                bool parsed =
                    MapColorTokenUtility
                        .TryGetColorFromToken(
                            token,
                            out AntColor color
                        );

                // Trường hợp này đáng lẽ đã bị validator chặn.
                if (!parsed)
                {
                    throw new InvalidOperationException(
                        $"Invalid map token '{token}' " +
                        $"at row {rowIndex}, column {x}."
                    );
                }

                definition.mapCells.Add(
                    new MapCellData
                    {
                        x = x,
                        y = localY,
                        color = color
                    }
                );
            }
        }
    }

    private static void ConvertLayout(
        LevelLayoutDto layoutDto,
        LevelDefinition definition)
    {
        for (int i = 0;
             i < layoutDto.waitingSlots.Count;
             i++)
        {
            GridPositionDto positionDto =
                layoutDto.waitingSlots[i];

            definition.waitingSlots.Add(
                ToVector2Int(positionDto)
            );
        }
    }

    private static void ConvertQueue(
        LevelQueueDto queueDto,
        LevelDefinition definition)
    {
        // Copy list để sort mà không làm đổi DTO ban đầu.
        List<QueueLaneDto> orderedLanes =
            new List<QueueLaneDto>(queueDto.lanes);

        orderedLanes.Sort(
            (left, right) =>
                left.id.CompareTo(right.id)
        );

        for (int laneListIndex = 0;
             laneListIndex < orderedLanes.Count;
             laneListIndex++)
        {
            QueueLaneDto laneDto =
                orderedLanes[laneListIndex];

            // Sau validator, lane phải đủ id 0, 1, 2.
            if (laneDto.id != laneListIndex)
            {
                throw new InvalidOperationException(
                    $"Expected lane id {laneListIndex}, " +
                    $"but received {laneDto.id}. " +
                    "DTO must be validated before conversion."
                );
            }

            definition.lanePositions.Add(
                ToVector2Int(laneDto.position)
            );

            // Giữ nguyên thứ tự card trong lane.
            for (int cardIndex = 0;
                 cardIndex < laneDto.cards.Count;
                 cardIndex++)
            {
                QueueCardDto cardDto =
                    laneDto.cards[cardIndex];

                bool parsed =
                    LevelJsonValidator.TryParseAntColor(
                        cardDto.color,
                        out AntColor color
                    );

                // Đáng lẽ validator đã chặn màu không hợp lệ.
                if (!parsed)
                {
                    throw new InvalidOperationException(
                        $"Invalid card color '{cardDto.color}' " +
                        $"at lane {laneDto.id}, card {cardIndex}."
                    );
                }

                definition.queueCards.Add(
                    new QueueCardData
                    {
                        color = color,
                        antCount = cardDto.antCount,
                        laneIndex = laneDto.id
                    }
                );
            }
        }
    }

    private static Vector2Int ToVector2Int(
        GridPositionDto dto)
    {
        return new Vector2Int(dto.x, dto.y);
    }
}