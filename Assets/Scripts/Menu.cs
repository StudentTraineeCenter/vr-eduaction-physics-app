using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;

// Řídí stránkované informační panely, jejich navigaci a společný vzhled nadpisů a tlačítek.
public class Menu : MonoBehaviour
{
    [System.Serializable]
    public class Page
    {
        public string heading;
        [TextArea(3, 8)] public string body;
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
    void Start()
    {
        ConfigureStyle();
        btn_next.onClick.AddListener(Next);
        btn_back.onClick.AddListener(Back);
        Show();
    }

    void ConfigureStyle()
    {
        if (heading != null)
        {
            heading.fontSize = 34f;
            heading.fontStyle = FontStyles.Bold;
            heading.color = new Color(0.45f, 0.82f, 1f, 1f);
            heading.alignment = TextAlignmentOptions.Center;
            heading.textWrappingMode = TextWrappingModes.Normal;
        }

        if (body != null)
        {
            body.fontSize = 26f;
            body.color = new Color(0.92f, 0.96f, 1f, 1f);
            body.alignment = TextAlignmentOptions.Left;
            body.textWrappingMode = TextWrappingModes.Normal;
            body.lineSpacing = 8f;
            body.richText = true;
        }

        if (panel != null)
        {
            Image background = panel.GetComponent<Image>();
            if (background != null)
                background.color = new Color(0.055f, 0.09f, 0.16f, 0.97f);
        }

        ConfigureButton(btn_back);
        ConfigureButton(btn_next);
    }

    void ConfigureButton(Button button)
    {
        if (button == null)
            return;

        Image image = button.GetComponent<Image>();
        if (image != null)
            image.color = new Color(0.16f, 0.36f, 0.56f, 1f);

        TMP_Text label = button.GetComponentInChildren<TMP_Text>();
        if (label != null)
        {
            label.fontSize = 24f;
            label.fontStyle = FontStyles.Bold;
            label.color = Color.white;
        }
    }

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
        heading.text = $"<b><color=#79DFFF>{pages[i].heading}</color></b>";
        body.text = FormatBody(pages[i].body);
        btn_back.gameObject.SetActive(i > 0);
        if (remove_panel)
            btn_next_text.text = i == pages.Length - 1 ? "Začít" : "Další";

        else
            btn_next.gameObject.SetActive(i < pages.Length-1);
    }

    string FormatBody(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;

        text = Regex.Replace(
            text,
            @"\b(elektrické pole|magnetické pole|siločáry|indukční čáry|Coulombův zákon|pravé ruky|levé ruky|kladný náboj|záporný náboj|elektrický náboj|magnetická indukce|proud)\b",
            match => $"<b><color=#79DFFF>{match.Value}</color></b>",
            RegexOptions.IgnoreCase);

        return text;
    }

}
