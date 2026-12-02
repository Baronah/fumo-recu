using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public static class ColorUtil
{
    public static Color clearWhite => new(1, 1, 1, 0);
    public static Color mint => new Color(0f, 1f, 0.67f);
    public static Color GetClearColorOf(Color c) => new(c.r, c.g, c.b, 0);

    public static string HP => "#00DE1B";
    public static string ATK => "#F00A0A";
    public static string ART => "#F205F2";
    public static string DEF => "#E0DD02";
    public static string RES => "#02D9E0";
    public static string ASPD => "#E6A709";
    public static string MSPD => "#00F0B5";
    public static string ARNG => "#DD09E8";
    public static string WEIGHT => "#CC06D6";
    public static string TIME => "#D9D907";
    public static string VAL => "#E37A09";
    public static string SHIFT => "#04A2DB";
    public static string DMG => "#ff4545";

    public static Color ColorFromHex(string hex)
    {
        if (string.IsNullOrEmpty(hex))
            return Color.white;
        hex = Regex.Replace(hex, @"[^0-9a-fA-F]", "");
        if (hex.Length == 6)
        {
            byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
            byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
            byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
            return new Color32(r, g, b, 255);
        }
        else if (hex.Length == 8)
        {
            byte r = byte.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
            byte g = byte.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
            byte b = byte.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
            byte a = byte.Parse(hex.Substring(6, 2), System.Globalization.NumberStyles.HexNumber);
            return new Color32(r, g, b, a);
        }
        return Color.white;
    }

    static Dictionary<string, string> Map => new()
    {
        { "hp", HP },
        { "atk", ATK },
        { "art", ART },
        { "def", DEF },
        { "res", RES },
        { "aspd", ASPD },
        { "mspd", MSPD },
        { "arng", ARNG },
        { "weight", WEIGHT },
        { "time", TIME },
        { "val", VAL },
        { "shift", SHIFT },
        { "dmg", DMG }
    };

    static readonly Regex statTag =
        new Regex(@"<(hp|atk|art|def|res|aspd|mspd|arng|weight|val|time|shift|dmg)>(.*?)</\1>",
                  RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    public static string Resolve(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;

        var map = Map;
        return statTag.Replace(text, m =>
        {
            string key = m.Groups[1].Value.ToLowerInvariant();
            string body = m.Groups[2].Value;
            return map.TryGetValue(key, out var hex)
                ? $"<color={hex}>{body}</color>"
                : body;
        });
    }
}