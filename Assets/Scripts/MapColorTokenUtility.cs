using UnityEngine;

public static class MapColorTokenUtility
{
    public static bool TryGetColorFromToken(char c, out AntColor color)
    {
        switch (c)
        {
            case 'R':
                color = AntColor.Red;
                return true;

            case 'W':
                color = AntColor.White;
                return true;

            case 'P':
                color = AntColor.Pink;
                return true;

            case 'B':
                color = AntColor.Blue;
                return true;

            case 'Y':
                color = AntColor.Yellow;
                return true;

            case 'G':
                color = AntColor.Green;
                return true;

            case 'U':
                color = AntColor.Purple;
                return true;

            case 'C':
                color = AntColor.Cyan;
                return true;

            case 'D':
                color = AntColor.DarkBlue;
                return true;

            case 'O':
                color = AntColor.Orange;
                return true;

            case 'N':
                color = AntColor.Brown;
                return true;

            case 'A':
                color = AntColor.Gray;
                return true;

            case 'K':
                color = AntColor.Black;
                return true;

            case 'E':
                color = AntColor.Beige;
                return true;

            default:
                color = default;
                return false;
        }
    }

    public static char GetTokenFromColor(AntColor color)
    {
        switch (color)
        {
            case AntColor.Red:
                return 'R';

            case AntColor.White:
                return 'W';

            case AntColor.Pink:
                return 'P';

            case AntColor.Blue:
                return 'B';

            case AntColor.Yellow:
                return 'Y';

            case AntColor.Green:
                return 'G';

            case AntColor.Purple:
                return 'U';

            case AntColor.Cyan:
                return 'C';

            case AntColor.DarkBlue:
                return 'D';

            case AntColor.Orange:
                return 'O';

            case AntColor.Brown:
                return 'N';

            case AntColor.Gray:
                return 'A';

            case AntColor.Black:
                return 'K';

            case AntColor.Beige:
                return 'E';

            default:
                return '.';
        }
    }

    public static Color GetDisplayColor(AntColor color)
    {
        switch (color)
        {
            case AntColor.Red:
                return new Color32(235, 55, 55, 255);

            case AntColor.White:
                return new Color32(240, 240, 235, 255);

            case AntColor.Pink:
                return new Color32(255, 120, 175, 255);

            case AntColor.Blue:
                return new Color32(45, 110, 230, 255);

            case AntColor.Green:
                return new Color32(35, 190, 75, 255);

            case AntColor.Yellow:
                return new Color32(245, 215, 35, 255);

            case AntColor.Purple:
                return new Color32(135, 60, 200, 255);

            case AntColor.Cyan:
                return new Color32(35, 190, 220, 255);

            case AntColor.DarkBlue:
                return new Color32(30, 65, 90, 255);

            case AntColor.Orange:
                return new Color32(245, 130, 25, 255);

            case AntColor.Brown:
                return new Color32(125, 70, 25, 255);

            case AntColor.Gray:
                return new Color32(135, 145, 150, 255);

            case AntColor.Black:
                return new Color32(25, 25, 25, 255);

            case AntColor.Beige:
                return new Color32(225, 185, 140, 255);

            default:
                return new Color32(255, 0, 255, 255);
        }
    }
}