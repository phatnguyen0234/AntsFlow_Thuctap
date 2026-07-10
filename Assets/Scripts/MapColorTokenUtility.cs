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

            default:
                color = AntColor.Red;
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

            default:
                return '.';
        }
    }

    public static Color GetDisplayColor(AntColor color)
    {
        switch (color)
        {
            case AntColor.Red:
                return UnityEngine.Color.red;

            case AntColor.Blue:
                return UnityEngine.Color.blue;

            case AntColor.Green:
                return UnityEngine.Color.green;

            case AntColor.Yellow:
                return UnityEngine.Color.yellow;

            case AntColor.Purple:
                return new UnityEngine.Color(0.5f, 0f, 0.5f);

            case AntColor.White:
                return UnityEngine.Color.white;

            case AntColor.Pink:
                return new UnityEngine.Color(1f, 0.75f, 0.8f);

            default:
                return new UnityEngine.Color(0.2f, 0.2f, 0.2f);
        }
    }
}