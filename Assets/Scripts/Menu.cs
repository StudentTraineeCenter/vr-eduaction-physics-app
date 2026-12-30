// Informační panel se stránkami: listování tlačítky Zpět a Další, jednotný vzhled
// a zvýraznění důležitých slov v textu (vzhled určuje UITheme).

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Menu : MonoBehaviour
{
    // Jedna stránka: nadpis a text.
    [System.Serializable]
    public class Page
    {
        public string heading;
        [TextArea(3, 8)] public string body;
    }

    // Obsah panelu, vyplňuje se v Inspectoru.
    public Page[] pages;
    public TMP_Text heading;
    public TMP_Text body;

    // Tlačítka pro listování.
    public Button btn_back;
    public Button btn_next;

    // Objekt skrytý po stisku Další na poslední stránce.
    public GameObject panel; 
    public TMP_Text btn_next_text;

    // Zapnuto: na poslední stránce zůstane tlačítko "Začít", které panel zavře.
    // Vypnuto: tlačítko Další se na poslední stránce skryje.
    public bool remove_panel;
    [Tooltip("Připojí za stránky panelu stránky „O aplikaci / Licence“.")]
    public bool license_pages;

    // Index zobrazené stránky.
    int i;

    // Připojí licenční stránky (pokud jsou zapnuté), nastaví vzhled a zobrazí první stránku.
    void Start()
    {
        if (license_pages)
        {
            var all = new System.Collections.Generic.List<Page>(pages);
            all.AddRange(LicensePages.Create());
            pages = all.ToArray();
        }
        ConfigureStyle();
        btn_next.onClick.AddListener(Next);
        btn_back.onClick.AddListener(Back);
        Show();
    }

    // Sjednotí rozmístění, velikosti písma a barvy všech panelů.
    void ConfigureStyle()
    {
        if (heading != null)
        {
            heading.enableAutoSizing = false;
            heading.fontSize = UITheme.HeadingSize;
            heading.fontStyle = FontStyles.Bold;
            heading.color = UITheme.Heading;
            heading.alignment = TextAlignmentOptions.Center;
            heading.textWrappingMode = TextWrappingModes.Normal;
            Place(heading, new Vector2(0f, 195f), new Vector2(690f, 90f));
        }

        if (body != null)
        {
            body.enableAutoSizing = true;
            body.fontSizeMax = UITheme.PageSize;
            body.fontSizeMin = UITheme.PageMinSize;
            body.color = UITheme.Text;
            body.alignment = TextAlignmentOptions.TopLeft;
            body.textWrappingMode = TextWrappingModes.Normal;
            body.lineSpacing = 8f;
            body.richText = true;
            Place(body, new Vector2(0f, -8f), new Vector2(690f, 296f));
        }

        if (panel != null)
        {
            Image background = panel.GetComponent<Image>();
            if (background != null)
                background.color = UITheme.Background;
        }

        ConfigureButton(btn_back);
        ConfigureButton(btn_next);
    }

    // Umístí text vzhledem ke středu panelu a zruší okraje nastavené ve scéně.
    static void Place(TMP_Text text, Vector2 position, Vector2 size)
    {
        RectTransform rect = text.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        text.margin = Vector4.zero;
    }

    // Vzhled jednoho tlačítka.
    void ConfigureButton(Button button)
    {
        if (button == null)
            return;

        Image image = button.GetComponent<Image>();
        if (image != null)
            image.color = UITheme.Button;

        TMP_Text label = button.GetComponentInChildren<TMP_Text>();
        if (label != null)
        {
            // Automatická velikost ze scény by jinak nastavenou velikost přepsala.
            label.enableAutoSizing = false;
            label.fontSize = UITheme.ButtonSize;
            label.fontStyle = FontStyles.Bold;
            label.color = Color.white;
        }
    }

    // Další stránka; na poslední panel zavře.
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
    
    // Předchozí stránka.
    void Back()
    {
        i = Mathf.Max(0, i - 1);
        Show();
    }

    // Vypíše aktuální stránku a upraví viditelnost tlačítek.
    void Show()
    {
        heading.text = pages[i].heading;
        body.text = UITheme.Highlight(pages[i].body.Trim());
        btn_back.gameObject.SetActive(i > 0);
        if (remove_panel)
            btn_next_text.text = i == pages.Length - 1 ? "Začít" : "Další";

        else
            btn_next.gameObject.SetActive(i < pages.Length-1);
    }
}
