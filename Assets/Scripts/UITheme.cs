// Společný vzhled všech panelů (barvy, velikosti písma) a zvýrazňování důležitých slov.
// Změna zde se projeví na informačních panelech (Menu) i na panelu náboje (ChargeSelectionPanel).

using System.Text.RegularExpressions;
using UnityEngine;

public static class UITheme
{
    public const float HeadingSize = 34f;
    public const float BodySize = 26f;

    // Text informačních panelů; dlouhá stránka se zmenší nejvýš na PageMinSize, aby se vešla.
    public const float PageSize = 30f;
    public const float PageMinSize = 22f;

    public const float ButtonSize = 24f;

    public static readonly Color Background = new Color32(14, 23, 41, 247);
    public static readonly Color Text = new Color32(235, 244, 255, 255);
    public static readonly Color Heading = new Color32(121, 223, 255, 255);
    public static readonly Color Button = new Color32(31, 111, 178, 255);
    public static readonly Color DangerButton = new Color32(184, 50, 60, 255);
    public static readonly Color Positive = new Color32(255, 122, 122, 255);
    public static readonly Color Negative = new Color32(108, 180, 255, 255);
    public static readonly Color KeyWord = new Color32(255, 209, 102, 255);

    // Červeně kladné a severní, modře záporné a jižní (jako barvy nábojů a magnetů), žlutě pojmy a ovládání.
    // Vzory končí na \w*, aby zachytily i skloňované tvary.
    static readonly Regex Highlights = new Regex(
        @"\b(?:(?<positive>(?:kladn|severn)\w*(?:\s+(?:náboj|pól)\w*)?)" +
        @"|(?<negative>(?:záporn|jižn)\w*(?:\s+(?:náboj|pól)\w*)?)" +
        @"|(?<key>(?:elektromagnetick|elektrick|magnetick)\w*\s+(?:pol|náboj|indukc|monopól)\w*" +
        @"|siloč[aá][rř]\w*|indukční\w*\s+č[aá]r\w*|elementární\w*\s+náboj\w*|Coulombův\s+zákon|intenzit\w*" +
        @"|(?:prav|lev)\w*\s+(?:ruk|páčk|ovladač)\w*|boční\s+tlačítko|tlačítkem\s+A|teleport\w*|pákou|proud(?:u|em|y)?))\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    static readonly Regex OldColorTags = new Regex(@"</?color[^>]*>");

    // Vrátí text s barevně a tučně zvýrazněnými slovy (značky TextMeshPro).
    public static string Highlight(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        // Ručně vložené barvy ze scény se odstraní, aby byly barvy všude stejné.
        text = OldColorTags.Replace(text, "");

        return Highlights.Replace(text, match =>
        {
            Color color = match.Groups["positive"].Success ? Positive
                : match.Groups["negative"].Success ? Negative
                : KeyWord;
            return $"<b><color=#{ColorUtility.ToHtmlStringRGB(color)}>{match.Value}</color></b>";
        });
    }
}
