using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

// Dynamicky vytváří plovoucí ovládací panel pro úpravu vybraného elektrického náboje.
public class ChargeSelectionPanel : MonoBehaviour
{
    const float MinMagnitude = 0.1f;
    const float MaxMagnitude = 3f;

    ChargeSelection selectedCharge;
    Slider magnitudeSlider;
    TMP_Text magnitudeText;
    bool hasEdited;

    void Awake()
    {
        BuildUI();
        gameObject.SetActive(false);
    }

    public void Show(ChargeSelection charge)
    {
        if (selectedCharge != null && selectedCharge != charge)
            FinishEditing();

        selectedCharge = charge;
        hasEdited = false;
        magnitudeSlider.SetValueWithoutNotify(charge.Magnitude);
        UpdateMagnitudeText(charge.ChargeValue);
        gameObject.SetActive(true);
        UpdatePlacement();
    }

    void LateUpdate()
    {
        if (selectedCharge != null)
            UpdatePlacement();
    }

    void UpdatePlacement()
    {
        Camera camera = Camera.main;
        Vector3 up = camera != null ? camera.transform.up : selectedCharge.transform.up;
        Vector3 right = camera != null ? camera.transform.right : selectedCharge.transform.right;
        transform.position = selectedCharge.transform.position + right * 0.45f + up * 0.15f;

        if (camera != null)
            transform.rotation = Quaternion.LookRotation(transform.position - camera.transform.position);
        else
            transform.rotation = Quaternion.LookRotation(selectedCharge.transform.forward);
    }

    void BuildUI()
    {
        RectTransform root = GetComponent<RectTransform>();
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        canvas.sortingOrder = 20;

        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10f;
        gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();

        Image background = gameObject.AddComponent<Image>();
        background.color = new Color(0.055f, 0.09f, 0.16f, 0.97f);
        root.sizeDelta = new Vector2(520f, 310f);
        transform.localScale = Vector3.one * 0.0012f;

        CreateText(root, "Title", "Upravit hodnotu náboje", 34f, new Vector2(0f, 112f), new Vector2(460f, 48f),
            new Color(0.45f, 0.82f, 1f, 1f));
        magnitudeText = CreateText(root, "Magnitude", "", 25f, new Vector2(0f, 55f), new Vector2(460f, 42f), new Color(0.72f, 0.86f, 1f, 1f));

        magnitudeSlider = CreateSlider(root);
        RectTransform sliderRect = magnitudeSlider.GetComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
        sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.anchoredPosition = new Vector2(0f, 5f);
        sliderRect.sizeDelta = new Vector2(430f, 40f);
        magnitudeSlider.minValue = MinMagnitude;
        magnitudeSlider.maxValue = MaxMagnitude;
        magnitudeSlider.onValueChanged.AddListener(OnMagnitudeChanged);

        CreateButton(root, "RemoveCharge", "Odstranit", new Vector2(-115f, -100f), new Vector2(190f, 64f),
            new Color(0.72f, 0.17f, 0.2f, 1f), DeleteCharge);
        CreateButton(root, "Close", "Zavřít", new Vector2(115f, -100f), new Vector2(190f, 64f),
            new Color(0.16f, 0.36f, 0.56f, 1f), Close);
    }

    Slider CreateSlider(RectTransform parent)
    {
        GameObject sliderObject = new GameObject("MagnitudeSlider", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Slider));
        RectTransform sliderRect = sliderObject.GetComponent<RectTransform>();
        sliderRect.SetParent(parent, false);
        sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
        sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.pivot = new Vector2(0.5f, 0.5f);
        Image background = sliderObject.GetComponent<Image>();
        background.color = new Color(0.18f, 0.25f, 0.34f, 1f);

        GameObject fillObject = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.SetParent(sliderRect, false);
        fillRect.anchorMin = new Vector2(0f, 0.25f);
        fillRect.anchorMax = new Vector2(1f, 0.75f);
        fillRect.offsetMin = new Vector2(8f, 0f);
        fillRect.offsetMax = new Vector2(-8f, 0f);
        fillObject.GetComponent<Image>().color = new Color(0.12f, 0.68f, 0.88f, 1f);

        GameObject handleObject = new GameObject("Handle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform handleRect = handleObject.GetComponent<RectTransform>();
        handleRect.SetParent(sliderRect, false);
        handleRect.anchorMin = new Vector2(0.5f, 0.5f);
        handleRect.anchorMax = new Vector2(0.5f, 0.5f);
        handleRect.pivot = new Vector2(0.5f, 0.5f);
        handleRect.sizeDelta = new Vector2(28f, 38f);
        Image handle = handleObject.GetComponent<Image>();
        handle.color = Color.white;

        Slider slider = sliderObject.GetComponent<Slider>();
        slider.fillRect = fillRect;
        slider.handleRect = handleRect;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        return slider;
    }

    Button CreateButton(RectTransform parent, string name, string label, Vector2 position, Vector2 size, Color color, UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = buttonObject.GetComponent<Image>();
        image.color = color;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(onClick);

        TMP_Text text = CreateText(rect, "Label", label, 23f, Vector2.zero, size, Color.white);
        text.raycastTarget = false;
        return button;
    }

    TMP_Text CreateText(RectTransform parent, string name, string value, float fontSize, Vector2 position, Vector2 size, Color color)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = name == "Title" || name == "Magnitude" ? FontStyles.Bold : FontStyles.Normal;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        if (TMP_Settings.defaultFontAsset != null)
            text.font = TMP_Settings.defaultFontAsset;
        return text;
    }

    void OnMagnitudeChanged(float magnitude)
    {
        if (selectedCharge == null) return;

        hasEdited = true;
        selectedCharge.SetMagnitude(magnitude);
        UpdateMagnitudeText(selectedCharge.ChargeValue);
    }

    void UpdateMagnitudeText(float chargeValue)
    {
        magnitudeText.text = $"Hodnota náboje: {chargeValue:+0.0;-0.0}";
    }

    void DeleteCharge()
    {
        ChargeSelection charge = selectedCharge;
        selectedCharge = null;
        hasEdited = false;
        gameObject.SetActive(false);
        charge.Delete();
    }

    void Close()
    {
        FinishEditing();
        selectedCharge = null;
        gameObject.SetActive(false);
    }

    void FinishEditing()
    {
        if (hasEdited && selectedCharge != null)
            selectedCharge.FinishEditing();
        hasEdited = false;
    }
}
