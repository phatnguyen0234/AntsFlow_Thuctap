using System;
using System.Collections.Generic;
using UnityEngine;

public enum ColorMatchMode
{
    Exact,
    Nearest
}

[Serializable]
public class MapImportPaletteEntry
{
    public AntColor antColor;
    public Color referenceColor = Color.white;
}

[CreateAssetMenu(
    fileName = "MapImportPalette",
    menuName = "Game/Map Import Palette"
)]
public class MapImportPalette : ScriptableObject
{
    [SerializeField]
    private List<MapImportPaletteEntry> entries =
        new List<MapImportPaletteEntry>();

    public IReadOnlyList<MapImportPaletteEntry> Entries => entries;

    public bool TryMatchColor(
        Color32 sourceColor,
        ColorMatchMode matchMode,
        float tolerance,
        out AntColor matchedColor)
    {
        if (matchMode == ColorMatchMode.Exact)
        {
            return TryExactMatch(sourceColor, out matchedColor);
        }

        return TryNearestMatch(
            sourceColor,
            tolerance,
            out matchedColor
        );
    }

    private bool TryExactMatch(
        Color32 sourceColor,
        out AntColor matchedColor)
    {
        foreach (MapImportPaletteEntry entry in entries)
        {
            if (entry == null)
            {
                continue;
            }

            Color32 referenceColor = entry.referenceColor;

            if (sourceColor.Equals(referenceColor))
            {
                matchedColor = entry.antColor;
                return true;
            }
        }

        matchedColor = default;
        return false;
    }

    private bool TryNearestMatch(
        Color32 sourceColor,
        float tolerance,
        out AntColor matchedColor)
    {
        matchedColor = default;

        if (entries == null || entries.Count == 0)
        {
            return false;
        }

        float nearestDistance = float.MaxValue;
        bool foundCandidate = false;

        foreach (MapImportPaletteEntry entry in entries)
        {
            if (entry == null)
            {
                continue;
            }

            Color32 referenceColor = entry.referenceColor;

            float distance = CalculateNormalizedDistance(
                sourceColor,
                referenceColor
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                matchedColor = entry.antColor;
                foundCandidate = true;
            }
        }

        return foundCandidate && nearestDistance <= tolerance;
    }

    private static float CalculateNormalizedDistance(
        Color32 first,
        Color32 second)
    {
        float redDifference = first.r - second.r;
        float greenDifference = first.g - second.g;
        float blueDifference = first.b - second.b;

        float squaredDistance =
            redDifference * redDifference +
            greenDifference * greenDifference +
            blueDifference * blueDifference;

        float maximumDistance = Mathf.Sqrt(
            255f * 255f * 3f
        );

        return Mathf.Sqrt(squaredDistance) / maximumDistance;
    }

    [ContextMenu("Validate Palette")]
    private void ValidatePalette()
    {
        HashSet<AntColor> usedAntColors =
            new HashSet<AntColor>();

        HashSet<Color32> usedReferenceColors =
            new HashSet<Color32>();

        foreach (MapImportPaletteEntry entry in entries)
        {
            if (entry == null)
            {
                Debug.LogWarning(
                    $"{name}: Palette contains a null entry.",
                    this
                );

                continue;
            }

            if (!usedAntColors.Add(entry.antColor))
            {
                Debug.LogWarning(
                    $"{name}: Duplicate AntColor {entry.antColor}.",
                    this
                );
            }

            Color32 referenceColor = entry.referenceColor;

            if (!usedReferenceColors.Add(referenceColor))
            {
                Debug.LogWarning(
                    $"{name}: Duplicate color " +
                    $"#{ColorUtility.ToHtmlStringRGBA(referenceColor)}.",
                    this
                );
            }

            if (referenceColor.a == 0)
            {
                Debug.LogWarning(
                    $"{name}: {entry.antColor} has alpha 0. " +
                    "Transparent colors are treated as Empty.",
                    this
                );
            }
        }

        Debug.Log($"{name}: Palette validation completed.", this);
    }
}