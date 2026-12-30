// Společný vzhled všech panelů (barvy, velikosti písma) a zvýrazňování důležitých slov.
// Změna zde se projeví na informačních panelech (Menu) i na panelu náboje (ChargeSelectionPanel).

using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public static class UITheme
{
    public const float HeadingSize = 34f;

    // Nadpis stránek informačních panelů; panel náboje je užší a používá HeadingSize.
    public const float PageHeadingSize = 40f;
    public const float BodySize = 26f;

    // Text informačních panelů; dlouhá stránka se zmenší nejvýš na PageMinSize, aby se vešla.
    public const float PageSize = 30f;
    public const float PageMinSize = 22f;

    public const float ButtonSize = 24f;
    public const float PageNumberSize = 24f;

    public static readonly Color Background = new Color32(14, 23, 41, 247);
    public static readonly Color Text = new Color32(235, 244, 255, 255);
    public static readonly Color Heading = new Color32(121, 223, 255, 255);
    public static readonly Color Button = new Color32(31, 111, 178, 255);
    public static readonly Color DangerButton = new Color32(184, 50, 60, 255);
    public static readonly Color Positive = new Color32(255, 122, 122, 255);
    public static readonly Color Negative = new Color32(108, 180, 255, 255);
    public static readonly Color KeyWord = new Color32(232, 208, 150, 255);
    public static readonly Color PageNumber = new Color32(160, 178, 200, 255);

    // Červeně kladné a severní, modře záporné a jižní (jako barvy nábojů a magnetů), žlutě pojmy a ovládání.
    // Vzory končí na \w*, aby zachytily i skloňované tvary. Skupina "stem" zachytí jen kmen slova,
    // podle kterého se pozná stejný pojem v různých pádech.
    static readonly Regex Highlights = new Regex(
        @"\b(?:(?<positive>(?:kladn|severn)\w*(?:\s+(?:náboj|pól)\w*)?)" +
        @"|(?<negative>(?:záporn|jižn)\w*(?:\s+(?:náboj|pól)\w*)?)" +
        @"|(?<key>(?<stem>elektromagnetick|elektrick|magnetick)\w*\s+(?<stem>pol|náboj|indukc|monopól)\w*" +
        @"|(?<stem>siloč)[aá][rř]\w*|(?<stem>indukční)\w*\s+č[aá]r\w*|(?<stem>elementární)\w*\s+náboj\w*" +
        @"|(?<stem>Coulombův)\s+zákon|(?<stem>intenzit)\w*" +
        @"|(?<stem>prav|lev)\w*\s+(?<stem>ruk|páčk|ovladač)\w*" +
        @"|(?<stem>boční)\w*\s+tlačít\w*|(?<stem>spouš)(?:t\w*|ť)|(?<stem>tlačítkem\s+A)" +
        @"|(?<stem>teleport)\w*|(?<stem>pákou)|(?<stem>proud)(?:u|em|y)?))\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    static readonly Regex OldColorTags = new Regex(@"</?color[^>]*>");

    // Řádek začínající tabulátorem je vzorec.
    static readonly Regex Formula = new Regex(@"^\t(.+?)\r?$", RegexOptions.Multiline | RegexOptions.Compiled);

    // Vrátí text s barevně a tučně zvýrazněnými slovy (značky TextMeshPro).
    public static string Highlight(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        // Ručně vložené barvy ze scény se odstraní, aby byly barvy všude stejné.
        text = OldColorTags.Replace(text, "");
        text = Formula.Replace(text, "<align=center><size=120%>$1</size></align>");

        // Pojmy, které už na stránce byly zvýrazněné.
        HashSet<string> usedKeys = new HashSet<string>();

        return Highlights.Replace(text, match =>
        {
            if (match.Groups["key"].Success && !usedKeys.Add(KeyStem(match)))
                return match.Value;

            Color color = match.Groups["positive"].Success ? Positive
                : match.Groups["negative"].Success ? Negative
                : KeyWord;
            return $"<b><color=#{ColorUtility.ToHtmlStringRGB(color)}>{match.Value}</color></b>";
        });
    }

    // Spojí kmeny slov pojmu, např. "elektrického pole" i "elektrické pole" dá "elektrick pol".
    static string KeyStem(Match match)
    {
        string stem = "";
        foreach (Capture part in match.Groups["stem"].Captures)
            stem += part.Value.ToLowerInvariant() + " ";
        return stem;
    }
}
