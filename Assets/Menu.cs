using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor.Search;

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
        body.text = pages[i].body;
        btn_back.gameObject.SetActive(i > 0);
        if (remove_panel)
            btn_next_text.text = i == pages.Length - 1 ? "Začít" : "Další";

        else
            btn_next.gameObject.SetActive(i < pages.Length-1);
    }
}
