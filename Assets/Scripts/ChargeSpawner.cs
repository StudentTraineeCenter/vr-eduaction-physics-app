// Přidávání nábojů tlačítky: vytvoří kladnou nebo zápornou kuličku
// a zaregistruje ji do systému siločar.

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Charge_Spawner : MonoBehaviour
{
    public Field_Lines field_lines;

    // Prefab kladného (červeného) náboje.
    public GameObject positive_prefab;

    // Prefab záporného (modrého) náboje.
    public GameObject negative_prefab;

    // Místo, kde se nový náboj objeví.
    public Transform spawn_point;

    // Náhodný rozptyl kolem spawn_point (m).
    public float spread = 0.15f;

    // Velikost nového náboje.
    public float charge_magnitude = 1f;

    // Nejvyšší počet nábojů v místnosti.
    public int max_charges = 8;

    // Nejkratší doba mezi dvěma stisky (s); chvění prstu tak nepřidá dva náboje najednou.
    public float press_cooldown = 0.3f;
    float last_spawn_time = float.NegativeInfinity;

    // Jak dlouho (s) zůstane nad tlačítkem nápis o dosažení limitu.
    public float limit_message_time = 3f;
    GameObject limit_message;

    // Skryté kopie předloh. Předlohou bývá kulička přímo ze scény, kterou může uživatel
    // odstranit nebo zrovna držet; kopie zůstane použitelná.
    Transform template_holder;
    GameObject positive_template;
    GameObject negative_template;

    // Vytvoří kopie pod neaktivním objektem, takže se samy nespustí.
    void Awake()
    {
        GameObject holder = new GameObject("Charge Templates");
        holder.SetActive(false);
        template_holder = holder.transform;
        positive_template = CreateTemplate(positive_prefab);
        negative_template = CreateTemplate(negative_prefab);
    }

    GameObject CreateTemplate(GameObject prefab) =>
        prefab == null ? null : Instantiate(prefab, template_holder, false);

    void OnDestroy()
    {
        if (template_holder != null)
            Destroy(template_holder.gameObject);
        if (limit_message != null)
            Destroy(limit_message);
    }

    // Volají je tlačítka ve scéně.
    public void AddPositive() => Spawn(positive_template, +charge_magnitude);
    public void AddNegative() => Spawn(negative_template, -charge_magnitude);

    // Vytvoří náboj, pokud není dosažen limit.
    void Spawn(GameObject template, float value)
    {
        if (Time.time - last_spawn_time < press_cooldown) return;

        if (field_lines.charge_point != null && field_lines.charge_point.Length >= max_charges)
        {
            ShowLimitMessage();
            return;
        }

        // Náhodný posun, aby nový náboj nevznikl přesně na jiném (tam by pole nebylo definované).
        Vector3 pos = spawn_point.position + Random.insideUnitSphere * spread;
        last_spawn_time = Time.time;
        GameObject charge = Instantiate(template, pos, Quaternion.identity);
        field_lines.AddCharge(charge.transform, value);
    }

    // Zobrazí nápis nad tlačítkem; další stisk dobu zobrazení prodlouží.
    void ShowLimitMessage()
    {
        if (limit_message == null)
            limit_message = CreateLimitMessage();

        limit_message.SetActive(true);
        CancelInvoke(nameof(HideLimitMessage));
        Invoke(nameof(HideLimitMessage), limit_message_time);
    }

    void HideLimitMessage() => limit_message.SetActive(false);

    // Panel nemá tlačítko jako rodiče, protože by zdědil jeho nerovnoměrné měřítko.
    GameObject CreateLimitMessage()
    {
        GameObject panel = new GameObject("Charge Limit Message", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(Image));
        panel.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        panel.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 10f;
        panel.GetComponent<Image>().color = UITheme.Background;
        panel.GetComponent<RectTransform>().sizeDelta = new Vector2(400f, 80f);
        panel.transform.localScale = Vector3.one * 0.0018f;

        // Osa forward tlačítka míří do místnosti; text je čitelný proti směru své osy forward.
        panel.transform.SetPositionAndRotation(
            transform.position + Vector3.up * 0.35f + transform.forward * 0.1f,
            Quaternion.LookRotation(-transform.forward));

        GameObject label = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        RectTransform rect = label.GetComponent<RectTransform>();
        rect.SetParent(panel.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        TMP_Text text = label.GetComponent<TMP_Text>();
        text.text = "Maximální počet nábojů";
        text.fontSize = UITheme.BodySize;
        text.fontStyle = FontStyles.Bold;
        text.color = UITheme.KeyWord;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return panel;
    }
}