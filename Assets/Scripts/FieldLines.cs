// Siločáry elektrického pole (třída Field_Lines): spravuje seznam nábojů, pro každý kladný náboj
// vytvoří čáry se šipkami a přepočítá je, když se náboje pohnou nebo změní.

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class Field_Lines : MonoBehaviour
{
    // Polohy nábojů a jejich hodnoty; prvky se stejným indexem patří k sobě.
    [Header("Charges")]
    public Transform[] charge_point;
    public float[] charge_value;

    // Vzhled čar.
    [Header("Line Settings")]
    public Material line_material;
    public Color start_line_color = Color.red;
    public Color end_line_color = Color.blue;
    public float line_width = 0.015f;

    // Zda se mají čáry uzavírat do smyčky.
    public bool loop;

    // Šipka ukazující směr pole.
    public GameObject arrow_prefab;

    // Šipku dostane jen každá n-tá čára, jinak náboj vypadá jako ostnatá koule.
    [Min(1)] public int arrow_every = 6;

    // Šipky jsou po čáře rozházené v tomto rozmezí vzdáleností od jejího začátku (m).
    public float arrow_min_distance = 0.3f;
    public float arrow_max_distance = 1f;

    // Hustota čar: počet = lines_per_charge · hodnota náboje · layers · 2.
    [Header("Forcelines Settings")]
    public int lines_per_charge = 8;

    // Poloměr koule kolem náboje, na které čáry začínají.
    public float start_radius = 0.15f;

    // Délka jednoho kroku při sledování čáry.
    public float step_lenght = 0.05f;

    // Nejvyšší počet bodů jedné čáry.
    public int max_steps = 150;

    // Vzdálenost od záporného náboje, ve které čára končí.
    public float stop_distance = 0.1f;
    public int layers = 4;

    readonly List<Transform> arrows = new List<Transform>();
    readonly List<LineRenderer> lines = new List<LineRenderer>();

    // Pro každou čáru index náboje, ze kterého vychází, a posun jejího začátku.
    readonly List<int> sourceIdx = new List<int>();
    readonly List<Vector3> offsets = new List<Vector3>();
    Vector3[] buffer;

    // Poslední známé polohy nábojů pro zjištění pohybu.
    Vector3[] last_pos;

    // Zda jsou siločáry zapnuté (ovládá páka).
    public bool active;

    // Zda jde náboje vybrat, měnit a mazat. U magnetů vypnuto: jejich póly nelze upravit ani oddělit.
    public bool editable = true;

    // Vyžádá přepočet v dalším snímku.
    bool dirty = true;

    // Připraví pole poloh a přidá nábojům možnost výběru.
    void Awake()
    {
        last_pos = charge_point == null
            ? Array.Empty<Vector3>()
            : new Vector3[charge_point.Length];

        if (charge_point == null) return;
        for (int i = 0; i < charge_point.Length; i++)
            if (charge_point[i] != null)
                AttachChargeSelection(charge_point[i]);
    }

    // Zapne nebo vypne čáry; volá ji páka.
    public void SetFieldVisible(bool on)
    {
        active = on;
        for (int i = 0; i < lines.Count; i++)
            if (lines[i] != null) lines[i].enabled = on;

        // Šipky se vypínají hned; zapne je až přepočet (Rebuild) u čar, které mají kam směřovat.
        if (!on)
            for (int i = 0; i < arrows.Count; i++)
                if (arrows[i] != null) arrows[i].gameObject.SetActive(false);
        if (on) dirty = true;
    }

    // Přepočítá čáry, jen když se něco změnilo, aby se neplýtvalo výkonem.
    void Update()
    {
        if (!active || charge_point == null) return;

        if (last_pos.Length != charge_point.Length)
            last_pos = new Vector3[charge_point.Length];

        bool changed = dirty;
        dirty = false;

        for (int i = 0; i < charge_point.Length; i++)
        {
            if (charge_point[i] == null)
                continue;

            Vector3 p = charge_point[i].position;
            if (p != last_pos[i])
            {
                last_pos[i] = p;
                changed = true;
            }    
        }
        if (!changed) return;

        if (lines.Count == 0) CreateLine();
        else Rebuild();
    }

    // Smaže staré čáry a vytvoří nové pro všechny kladné náboje.
    public void CreateLine()
    {
        if (charge_point == null || charge_value == null)
        {
            Debug.LogError("Assign both charge_point and charge_value before creating field lines.", this);
            return;
        }

        if (charge_value.Length < charge_point.Length)
        {
            Debug.LogError("charge_value must contain a value for every entry in charge_point.", this);
            return;
        }

        ClearLines();
        buffer = new Vector3[max_steps];
        for (int c = 0; c < charge_point.Length; c++)
        {
            if (charge_point[c] == null || charge_value[c] < 0f) continue;
            int count = Mathf.RoundToInt(lines_per_charge * charge_value[c]) * layers * 2;

            // Začátky čar se rozloží rovnoměrně po kouli (Fibonacciho spirála se zlatým úhlem).
            float goldenAngle = Mathf.PI * (3f - Mathf.Sqrt(5f));
            for (int k = 0; k < count; k++)
            {
                float y = 1f - 2f * (k + 0.5f) / count;
                float radius = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
                float angle = goldenAngle * k;
                offsets.Add(start_radius * new Vector3(radius * Mathf.Cos(angle), y, radius * Mathf.Sin(angle)));
                sourceIdx.Add(c);
                LineRenderer line = NewLine();
                line.enabled = active;
                lines.Add(line);
                // Seznam šipek má stejné indexy jako čáry; čáry bez šipky mají null.
                bool hasArrow = (lines.Count - 1) % Mathf.Max(1, arrow_every) == 0;
                arrows.Add(hasArrow ? Instantiate(arrow_prefab, transform).transform : null);
            }
        }
        Rebuild();
    }

    // Vytvoří nastavený LineRenderer.
    LineRenderer NewLine()
    {
        GameObject game_object = new GameObject("FieldLine");
        game_object.transform.SetParent(transform, false);
        LineRenderer lr = game_object.AddComponent<LineRenderer>();
        lr.sharedMaterial = line_material;
        lr.startColor = start_line_color;
        lr.endColor = end_line_color;
        lr.startWidth = line_width;
        lr.endWidth = line_width;

        lr.useWorldSpace = true;
        lr.shadowCastingMode = ShadowCastingMode.Off;
        lr.receiveShadows = false;
        return lr;
    }

    // Přepočítá body existujících čar a umístí šipky.
    public void Rebuild()
    {
        for (int i = 0; i < lines.Count; i++)
        {
            if (charge_point[sourceIdx[i]] == null)
                continue;

            Vector3 start = charge_point[sourceIdx[i]].position + offsets[i];
            int n = Field.Trace(start, charge_point, charge_value, buffer, step_lenght, stop_distance, out bool stoppedByWeakField);
            lines[i].positionCount = n;
            for (int point = 0; point < n; point++)
                lines[i].SetPosition(point, buffer[point]);
            lines[i].loop = loop && !stoppedByWeakField;
            if (arrows[i] == null) continue;

            arrows[i].gameObject.SetActive(active && n > 1);
            if (n > 1)
            {
                int m = ArrowIndex(i, n);
                arrows[i].SetPositionAndRotation(buffer[m], Quaternion.LookRotation(buffer[m + 1] - buffer[m]));
            }
        }
    }

    // Bod čáry, na kterém bude šipka. Každá šipka má jinou vzdálenost (násobky zlatého řezu),
    // aby netvořily kolem náboje jednu slupku. Na krátké čáře zůstane v její prostřední třetině.
    int ArrowIndex(int line, int pointCount)
    {
        int last = pointCount - 2;
        float step = Mathf.Max(step_lenght, 0.005f);
        float from = Mathf.Min(arrow_min_distance / step, last / 3f);
        float to = Mathf.Min(arrow_max_distance / step, last * 2f / 3f);
        float t = Mathf.Repeat(line / Mathf.Max(1, arrow_every) * 0.618034f, 1f);
        return Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(from, to, t)), 0, last);
    }

    // Zruší všechny čáry i jejich šipky.
    private void ClearLines()
    {
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i] != null)
                Destroy(lines[i].gameObject);
        }

        for (int i = 0; i < arrows.Count; i++)
        {
            if (arrows[i] != null)
                Destroy(arrows[i].gameObject);
        }
    
        lines.Clear();
        arrows.Clear();
        sourceIdx.Clear();
        offsets.Clear();
    }

    // Přidá náboj do simulace.
    public void AddCharge(Transform point, float value)
    {
        int n = charge_point == null ? 0 : charge_point.Length;
        Array.Resize(ref charge_point, n + 1);
        Array.Resize(ref charge_value, n + 1);
        charge_point[n] = point;
        charge_value[n] = value;

        AttachChargeSelection(point);
        ClearLines();
        dirty = true;
    }

    // Zajistí, aby šel náboj vybrat a upravit ovladačem (jen když je to povolené).
    void AttachChargeSelection(Transform point)
    {
        if (!editable) return;

        ChargeSelection selection = point.GetComponent<ChargeSelection>();
        if (selection == null)
            selection = point.gameObject.AddComponent<ChargeSelection>();
        selection.Initialize(this);
    }

    // Zjistí hodnotu daného náboje.
    public bool TryGetChargeValue(Transform point, out float value)
    {
        if (charge_point == null || charge_value == null)
        {
            value = 0f;
            return false;
        }

        for (int i = 0; i < charge_point.Length; i++)
        {
            if (i < charge_value.Length && charge_point[i] == point)
            {
                value = charge_value[i];
                return true;
            }
        }

        value = 0f;
        return false;
    }

    // Změní velikost náboje a zachová znaménko.
    public void SetChargeMagnitude(Transform point, float magnitude)
    {
        if (charge_point == null || charge_value == null) return;

        for (int i = 0; i < charge_point.Length; i++)
        {
            if (i >= charge_value.Length || charge_point[i] != point) continue;

            charge_value[i] = Mathf.Sign(charge_value[i]) * magnitude;
            dirty = true;
            return;
        }
    }

    // Odebere náboj a posune zbylé prvky obou polí.
    public bool RemoveCharge(Transform point)
    {
        if (charge_point == null || charge_value == null) return false;

        int index = Array.IndexOf(charge_point, point);
        if (index < 0) return false;

        int newLength = charge_point.Length - 1;
        for (int i = index; i < newLength; i++)
        {
            charge_point[i] = charge_point[i + 1];
            charge_value[i] = charge_value[i + 1];
        }

        Array.Resize(ref charge_point, newLength);
        Array.Resize(ref charge_value, newLength);
        last_pos = new Vector3[newLength];
        ClearLines();
        dirty = true;
        return true;
    }

    // Vynutí vytvoření čar od začátku.
    public void RefreshLines()
    {
        ClearLines();
        dirty = true;
    }

}