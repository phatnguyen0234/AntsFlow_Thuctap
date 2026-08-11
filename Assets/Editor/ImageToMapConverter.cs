using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class UnknownMapPixel
{
    public int x;
    public int y;
    public Color32 color;

    public UnknownMapPixel(int x, int y, Color32 color)
    {
        this.x = x;
        this.y = y;
        this.color = color;
    }

    public string GetHexCode()
    {
        return "#" + ColorUtility.ToHtmlStringRGBA(color);
    }

    public override string ToString()
    {
        return $"({x}, {y}) {GetHexCode()}";
    }
}

public class ImageToMapConversionResult
{
    public char[,] map;

    public int width;
    public int height;

    public int coloredCellCount;
    public int emptyCellCount;
    public int unknownPixelCount;

    public List<UnknownMapPixel> unknownPixels =
        new List<UnknownMapPixel>();

    public bool HasUnknownPixels =>
        unknownPixelCount > 0;

    public int TotalCellCount =>
        width * height;
}

public static class ImageToMapConverter
{
    public const int RequiredWidth = 40;
    public const int RequiredHeight = 40;

    public const char EmptyToken = '.';
    public const char UnknownToken = '?';

    public static bool TryConvert(
        Texture2D texture,
        MapImportPalette palette,
        ColorMatchMode matchMode,
        float tolerance,
        byte alphaCutoff,
        out ImageToMapConversionResult result,
        out string errorMessage)
    {
        result = null;
        errorMessage = string.Empty;

        if (texture == null)
        {
            errorMessage = "Chưa chọn Source PNG.";
            return false;
        }

        if (palette == null)
        {
            errorMessage = "Chưa chọn Map Import Palette.";
            return false;
        }

        if (texture.width != RequiredWidth ||
            texture.height != RequiredHeight)
        {
            errorMessage =
                $"Ảnh phải có kích thước " +
                $"{RequiredWidth}x{RequiredHeight}. " +
                $"Ảnh hiện tại là {texture.width}x{texture.height}.";

            return false;
        }

        if (!texture.isReadable)
        {
            errorMessage =
                "Texture chưa bật Read/Write Enabled. " +
                "Hãy chọn ảnh trong Project, mở Import Settings, " +
                "bật Read/Write Enabled rồi bấm Apply.";

            return false;
        }

        tolerance = Mathf.Clamp01(tolerance);

        Color32[] pixels = texture.GetPixels32();

        int expectedPixelCount =
            RequiredWidth * RequiredHeight;

        if (pixels == null ||
            pixels.Length != expectedPixelCount)
        {
            errorMessage =
                $"Không đọc đủ pixel. Mong đợi " +
                $"{expectedPixelCount}, thực tế " +
                $"{pixels?.Length ?? 0}.";

            return false;
        }

        result = new ImageToMapConversionResult
        {
            width = RequiredWidth,
            height = RequiredHeight,
            map = new char[RequiredWidth, RequiredHeight]
        };

        for (int y = 0; y < RequiredHeight; y++)
        {
            for (int x = 0; x < RequiredWidth; x++)
            {
                int pixelIndex =
                    y * RequiredWidth + x;

                Color32 pixel = pixels[pixelIndex];

                if (pixel.a <= alphaCutoff)
                {
                    result.map[x, y] = EmptyToken;
                    result.emptyCellCount++;
                    continue;
                }

                bool matched = palette.TryMatchColor(
                    pixel,
                    matchMode,
                    tolerance,
                    out AntColor antColor
                );

                if (matched)
                {
                    result.map[x, y] =
                        MapColorTokenUtility
                            .GetTokenFromColor(antColor);

                    result.coloredCellCount++;
                    continue;
                }

                result.map[x, y] = UnknownToken;
                result.unknownPixelCount++;

                result.unknownPixels.Add(
                    new UnknownMapPixel(x, y, pixel)
                );
            }
        }

        return true;
    }
}