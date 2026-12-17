using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Menu : MonoBehaviour
{
    const string FractionStart = "[[fraction]]";
    const string FractionEnd = "[[/fraction]]";
    const string FractionSeparator = "\n---\n";

    [System.Serializable]
    public class Page
    {
        public string heading;
        [TextArea(3, 8)] public string body;
    }

    sealed class BodyElement
    {
        public string text;
        public string numerator;
        public string denominator;
        public bool isFraction;
    }

    public Page[] pages;
    public TMP_Text heading;
    public TMP_Text body;
    public Button btn_back;
    public Button btn_next;
    public GameObject panel; 
    public TMP_Text btn_next_text;
    public bool remove_panel;

    int i;
    GameObject bodyContentRoot;

    void Start()
    {
        btn_next.onClick.AddListener(Next);
        btn_back.onClick.AddListener(Back);
        Show();
    }

    // Update is called once per frame
    void Next()
    {
        if (i >= pages.Length-1)
        {
            panel.SetActive(false);
            return;
        }
        i++;
        Show();
    }
    
    void Back()
    {
        i = Mathf.Max(0, i - 1);
        Show();
    }

    void Show()
    {
        heading.text = pages[i].heading;
        ShowBody(pages[i].body);
        btn_back.gameObject.SetActive(i > 0);
        if (remove_panel)
            btn_next_text.text = i == pages.Length - 1 ? "Začít" : "Další";

        else
            btn_next.gameObject.SetActive(i < pages.Length-1);
    }

    void ShowBody(string text)
    {
        if (!TryParseBody(text, out List<BodyElement> elements, out string error))
        {
            Debug.LogError($"Menu: {error} (stránka \"{pages[i].heading}\").", this);
            ClearBodyContent();
            body.text = text;
            return;
        }

        bool hasFractions = false;
        for (int elementIndex = 0; elementIndex < elements.Count; elementIndex++)
            hasFractions |= elements[elementIndex].isFraction;

        ClearBodyContent();
        if (!hasFractions)
        {
            body.text = text;
            return;
        }

        body.text = string.Empty;
        bodyContentRoot = new GameObject("Formatted body", typeof(RectTransform), typeof(VerticalLayoutGroup));
        bodyContentRoot.transform.SetParent(body.transform, false);

        RectTransform rootRect = (RectTransform)bodyContentRoot.transform;
        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        VerticalLayoutGroup bodyLayout = bodyContentRoot.GetComponent<VerticalLayoutGroup>();
        bodyLayout.childAlignment = TextAnchor.UpperLeft;
        bodyLayout.childControlWidth = true;
        bodyLayout.childControlHeight = true;
        bodyLayout.childForceExpandWidth = true;
        bodyLayout.childForceExpandHeight = false;
        bodyLayout.spacing = 0f;

        foreach (BodyElement element in elements)
        {
            if (element.isFraction)
                AddFractionBlock(bodyContentRoot.transform, element.numerator, element.denominator);
            else if (!string.IsNullOrWhiteSpace(element.text))
                AddTextBlock(bodyContentRoot.transform, element.text);
        }
    }

    bool TryParseBody(string text, out List<BodyElement> elements, out string error)
    {
        elements = new List<BodyElement>();
        error = null;
        if (text == null)
            text = string.Empty;
        text = text.Replace("\r\n", "\n");
        int cursor = 0;

        while (true)
        {
            int start = text.IndexOf(FractionStart, cursor, System.StringComparison.Ordinal);
            if (start < 0)
            {
                if (text.IndexOf(FractionEnd, cursor, System.StringComparison.Ordinal) >= 0)
                {
                    error = "Chybí začátek bloku zlomku.";
                    return false;
                }

                if (cursor < text.Length)
                    elements.Add(new BodyElement { text = text.Substring(cursor) });
                return true;
            }

            int end = text.IndexOf(FractionEnd, start + FractionStart.Length, System.StringComparison.Ordinal);
            if (end < 0)
            {
                error = "Zlomkový blok nemá ukončovací značku [[/fraction]].";
                return false;
            }

            string fraction = text.Substring(start + FractionStart.Length, end - start - FractionStart.Length);
            int separator = fraction.IndexOf(FractionSeparator, System.StringComparison.Ordinal);
            if (separator < 0)
            {
                error = "V bloku zlomku chybí řádek --- mezi čitatelem a jmenovatelem.";
                return false;
            }

            string numerator = fraction.Substring(0, separator).Trim();
            string denominator = fraction.Substring(separator + FractionSeparator.Length).Trim();
            if (numerator.Length == 0 || denominator.Length == 0)
            {
                error = "Čitatel ani jmenovatel zlomku nesmí být prázdný.";
                return false;
            }

            if (start > cursor)
                elements.Add(new BodyElement { text = text.Substring(cursor, start - cursor) });

            elements.Add(new BodyElement
            {
                numerator = numerator,
                denominator = denominator,
                isFraction = true
            });
            cursor = end + FractionEnd.Length;
        }
    }

    void AddTextBlock(Transform parent, string text)
    {
        TMP_Text block = CreateText(parent, text, body.fontSize, body.alignment, true);
        block.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, body.rectTransform.rect.width);
        block.ForceMeshUpdate();

        LayoutElement layout = block.gameObject.AddComponent<LayoutElement>();
        layout.flexibleWidth = 1f;
        layout.preferredHeight = Mathf.Max(block.preferredHeight, body.fontSize);
    }

    void AddFractionBlock(Transform parent, string numerator, string denominator)
    {
        GameObject fractionObject = new GameObject(
            "Fraction",
            typeof(RectTransform),
            typeof(VerticalLayoutGroup),
            typeof(LayoutElement));
        fractionObject.transform.SetParent(parent, false);

        VerticalLayoutGroup fractionLayout = fractionObject.GetComponent<VerticalLayoutGroup>();
        fractionLayout.childAlignment = TextAnchor.MiddleCenter;
        fractionLayout.childControlWidth = true;
        fractionLayout.childControlHeight = true;
        fractionLayout.childForceExpandWidth = false;
        fractionLayout.childForceExpandHeight = false;
        fractionLayout.spacing = 1f;

        float fractionFontSize = body.fontSize * 0.85f;
        TMP_Text numeratorText = CreateText(fractionObject.transform, numerator, fractionFontSize, TextAlignmentOptions.Center, false);
        TMP_Text denominatorText = CreateText(fractionObject.transform, denominator, fractionFontSize, TextAlignmentOptions.Center, false);

        numeratorText.ForceMeshUpdate();
        denominatorText.ForceMeshUpdate();
        float width = Mathf.Max(numeratorText.preferredWidth, denominatorText.preferredWidth);
        float numeratorHeight = Mathf.Max(numeratorText.preferredHeight, fractionFontSize);
        float denominatorHeight = Mathf.Max(denominatorText.preferredHeight, fractionFontSize);

        SetPreferredSize(numeratorText, width, numeratorHeight);
        SetPreferredSize(denominatorText, width, denominatorHeight);

        GameObject barObject = new GameObject("Fraction bar", typeof(RectTransform), typeof(RawImage), typeof(LayoutElement));
        barObject.transform.SetParent(fractionObject.transform, false);
        RawImage bar = barObject.GetComponent<RawImage>();
        bar.texture = Texture2D.whiteTexture;
        bar.color = body.color;
        bar.raycastTarget = false;
        SetPreferredSize(bar, width, Mathf.Max(1f, fractionFontSize * 0.045f));

        LayoutElement fractionSize = fractionObject.GetComponent<LayoutElement>();
        fractionSize.flexibleWidth = 1f;
        fractionSize.preferredHeight = numeratorHeight + denominatorHeight + fractionLayout.spacing * 2f
                                      + Mathf.Max(1f, fractionFontSize * 0.045f);
    }

    TMP_Text CreateText(Transform parent, string text, float fontSize, TextAlignmentOptions alignment, bool wrap)
    {
        GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        TextMeshProUGUI textComponent = textObject.GetComponent<TextMeshProUGUI>();
        textComponent.font = body.font;
        textComponent.fontSharedMaterial = body.fontSharedMaterial;
        textComponent.fontSize = fontSize;
        textComponent.fontStyle = body.fontStyle;
        textComponent.fontWeight = body.fontWeight;
        textComponent.color = body.color;
        textComponent.alignment = alignment;
        textComponent.richText = body.richText;
        textComponent.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        textComponent.overflowMode = TextOverflowModes.Overflow;
        textComponent.margin = Vector4.zero;
        textComponent.raycastTarget = false;
        textComponent.text = text;

        RectTransform rect = textComponent.rectTransform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, body.rectTransform.rect.width);
        return textComponent;
    }

    static void SetPreferredSize(Graphic graphic, float width, float height)
    {
        LayoutElement layout = graphic.gameObject.AddComponent<LayoutElement>();
        layout.preferredWidth = width;
        layout.preferredHeight = height;
    }

    void ClearBodyContent()
    {
        if (bodyContentRoot == null)
            return;

        Destroy(bodyContentRoot);
        bodyContentRoot = null;
    }
}
