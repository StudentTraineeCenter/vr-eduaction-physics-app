// Magnetické indukční čáry kolem ohebného vodiče s proudem (navzdory názvu nejde o elektrické pole).
// Vodič se rozdělí na krátké úseky, pole se sečte podle Biotova–Savartova zákona
// a čáry se sledují numerickou integrací. Tvar vodiče dodává CableGuide.

using UnityEngine;

public class CableElectricField : MonoBehaviour
{
    // Metoda sledování čáry: Euler je rychlejší, RK4 přesnější (čáry se lépe uzavírají).
    public enum Integrator {Euler, RK4}

    // Vodič, kolem kterého se pole počítá.
    [Header("Cable")]
    public CableGuide cable;
    [Min(0f)]
    [Tooltip("Current in A. Flows from the first attachment point to the last.")]
    public float current = 10f;

    // Počet míst podél vodiče, kde se kreslí skupina čar.
    [Header("Field lines")]
    [Range(1, 8)] public int count = 3;

    // Počáteční vzdálenosti čar od vodiče v metrech; každá hodnota znamená jednu čáru ve skupině.
    public float[] radii = {0.1f, 0.2f, 0.3f};

    [Header("Integration")]
    public Integrator integrator = Integrator.RK4;

    // Nejvyšší počet kroků jedné čáry.
    public int max_steps = 300;

    // Délka kroku = step_factor · vzdálenost od vodiče, omezená na step_min až step_max (metry).
    // U vodiče, kde se pole mění rychle, jsou tak kroky kratší.
    public float step_factor = 0.15f;
    public float step_min = 0.005f;
    public float step_max = 0.05f;

    // Dál od vodiče, než je tato vzdálenost (m), se čára nesleduje.
    public float range = 1f;

    [Header("Design")]
    public Material material;
    public float line_width = 0.01f;

    // Barva čáry: od weak (slabé pole) po strong; plné barvy strong dosáhne pole
    // odpovídající přímému vodiči ve vzdálenosti reference_distance (m).
    // Červená a modrá se nepoužívají, protože jinde značí kladný a záporný náboj.
    public float reference_distance = 0.1f;
    public Color32 weak = new Color32(70, 50, 120, 255);
    public Color32 strong = new Color32(240, 190, 110, 255);

    // Konstanta μ₀/4π v T·m/A.
    const float MU0_OVER_4PI = 1e-7f;

    // Blíž k vodiči se čára nesleduje, pole tam roste nade všechny meze.
    const float MIN_DISTANCE = 0.01f;

    // Středy úseků vodiče.
    Vector3[] sources;

    // Vektory úseků (směr a délka), v Biotově–Savartově zákoně dl.
    Vector3[] current_vector;

    // Pomocné pole bodů právě počítané čáry.
    Vector3[] buf;
    LineRenderer[] lines;
    bool done;

    // Zda jsou čáry zapnuté (ovládá páka).
    public bool active;

    float prev_current;

    void OnValidate()
    {
        current = Mathf.Max(0f, current);
    }

    // Zkontroluje nastavení a jednou vytvoří LineRenderery pro všechny čáry.
    void Awake()
    {
        current = Mathf.Max(0f, current);

        if (cable == null)
        {
            Debug.LogWarning("CableElectricField: chybí odkaz na vodič.", this);
            enabled = false;
            return;
        }

        if (material == null)
        {
            LineRenderer cableLine = cable.GetComponent<LineRenderer>();
            if (cableLine != null)
                material = cableLine.sharedMaterial;
        }

        if (material == null)
        {
            Debug.LogError("CableElectricField: chybí materiál pro vykreslení siločar.", this);
            enabled = false;
            return;
        }

        int segment = cable.segment_count;
        sources = new Vector3[segment];
        current_vector = new Vector3[segment];
        buf = new Vector3[max_steps + 2];

        lines = new LineRenderer[count * radii.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            var go = new GameObject("Silocara " + i);
            go.transform.SetParent(transform, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.sharedMaterial = material;
            lr.startWidth = line_width;
            lr.endWidth = line_width;
            lr.positionCount = 0;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.enabled = active;
            lines[i] = lr;
        }
        prev_current = current;
    }

    void Start()
    {
        RecomputeSources();
    }

    // Zapne nebo vypne čáry; volá ji páka.
    public void SetFieldVisible(bool on)
    {
        active = on;
        if (lines == null) return;

        for (int i = 0; i < lines.Length; i++)
            if (lines[i] != null) lines[i].enabled = on;

        // Vypnuté čáry se nepřepočítávají, proto se po zapnutí musí obnovit.
        if (on && done) PrepocitejCary();
    }

    // Po změně proudu překreslí čáry. Změnu tvaru vodiče hlásí událost CableGuide.
    void Update()
    {
        current = Mathf.Max(0f, current);

        if (done && !Mathf.Approximately(current, prev_current))
        {
            prev_current = current;
            if (active) PrepocitejCary();
        }
    }
    void OnEnable()
    {
        if (cable != null)
            cable.OnShapeChanged += RecomputeSources;
    }

    void OnDisable()
    {
        if (cable != null)
            cable.OnShapeChanged -= RecomputeSources;
    }

    // Z bodů vodiče spočítá středy a vektory úseků a překreslí čáry.
    void RecomputeSources()
    {
        if (cable == null || cable.Points == null || sources == null || current_vector == null)
            return;

        Vector3[] points = cable.Points;
        if (points.Length != sources.Length + 1)
            return;

        for (int i = 0; i < sources.Length; i++)
        {
            sources[i] = 0.5f * (points[i] + points[i+1]);
            current_vector[i] = points[i+1] - points[i];
        }
        done = true;
        if (active) PrepocitejCary();
    }

    // Pomůcka v editoru: zobrazí úseky, ze kterých se pole počítá.
    void OnDrawGizmos()
    {
        if (!done || sources == null || current_vector == null)
            return;

        Gizmos.color = Color.yellow;
        for (int i = 0; i < sources.Length; i++)
        {
            Gizmos.DrawSphere(sources[i], 0.01f);
            Gizmos.DrawRay(sources[i], current_vector[i]);
        }
    }

    // Magnetická indukce B v bodě p: B = (μ₀/4π) · I · Σ (dl × r) / |r|³.
    // V kódu je Cross(r, dl) schválně: Unity používá levotočivou soustavu, takže tento zápis
    // dává směr podle fyzikálního pravidla pravé ruky.
    public Vector3 Field(Vector3 p)
    {
        Vector3 B = Vector3.zero;
        for (int i = 0; i < sources.Length; i++)
        {
            Vector3 r = p - sources[i];
            float d2 = r.sqrMagnitude;
            if (d2 < 1e-10f) continue;
            B += Vector3.Cross(r, current_vector[i]) / (d2 * Mathf.Sqrt(d2));
        }
        return B * (MU0_OVER_4PI * current);
    }

    // Libovolný jednotkový vektor kolmý k t (směr, ve kterém se od vodiče odsadí začátky čar).
    static Vector3 Kolmo(Vector3 t)
    {
        Vector3 k = Vector3.Cross(t, Vector3.up);
        if (k.sqrMagnitude < 0.01f) k = Vector3.Cross(t, Vector3.right);
        return k.normalized;
    }

    // Jednotkový směr pole v bodě p; nula, pokud tam žádné pole není.
    Vector3 Direction(Vector3 p)
    {
        Vector3 B = Field(p);
        float m = B.magnitude;
        return m > 1e-12f ? B / m : Vector3.zero;
    }

    // Vzdálenost bodu p od nejbližšího úseku vodiče.
    float NearDistance(Vector3 p)
    {
        float min2 = float.MaxValue;
        for (int i = 0; i < sources.Length; i++)
        {
            float d2 = (p - sources[i]).sqrMagnitude;
            if (d2 < min2)
                min2 = d2;
        }
        return Mathf.Sqrt(min2);
    }

    // Posune bod o délku h podél pole zvolenou metodou.
    Vector3 Step(Vector3 p, float h)
    {
        if (integrator == Integrator.Euler)
            return p + h * Direction(p);

        return KrokRK4(p, h);
    }

    // Krok Rungeovou–Kuttovou metodou 4. řádu: vážený průměr čtyř odhadů směru.
    Vector3 KrokRK4(Vector3 p, float h)
    {
        Vector3 k1 = Direction(p);
        Vector3 k2 = Direction(p + 0.5f * h * k1);
        Vector3 k3 = Direction(p + 0.5f * h * k2);
        Vector3 k4 = Direction(p + h * k3);
        return p + (h / 6f) * (k1 + 2f * k2 + 2f * k3 + k4);
    }

    // Sleduje čáru z bodu start, uloží ji do buf a vrátí počet bodů.
    int Trace(Vector3 start)
    {
        Vector3 p = start;
        int n = 0;
        buf[n++] = p;

        for (int k = 0; k < max_steps; k++)
        {
            float d = NearDistance(p);
            if (d > range || d < MIN_DISTANCE) break;

            float h = Mathf.Clamp(step_factor * d, step_min, step_max);
            Vector3 dalsi = Step(p, h);
            if (dalsi == p) break;
            p = dalsi;
            buf[n++] = p;

            // Čára se vrátila na začátek: uzavřeme smyčku. Prvních pár kroků se nekontroluje.
            if (k > 8 && (p - start).sqrMagnitude < h * h)
            {
                buf[n - 1] = start;
                break;
            }
        }
        return n;
    }

    // Spočítá jednu čáru a obarví ji podle síly pole v jejím začátku.
    void NakresliCaru(LineRenderer lr, Vector3 start)
    {
        int n = Trace(start);
        lr.positionCount = n;
        for (int i = 0; i < n; i++)
            lr.SetPosition(i, buf[i]);

        float Bref = 2f * MU0_OVER_4PI * Mathf.Abs(current) / reference_distance;
        float t = Bref > 0f ? Mathf.Clamp01(Field(start).magnitude / Bref) : 0f;
        Color c = Color.Lerp(weak, strong, t);
        lr.startColor = c;
        lr.endColor = c;
    }

    // Rozmístí začátky čar rovnoměrně podél vodiče a všechny čáry překreslí.
    void PrepocitejCary()
    {
        int usek = cable.segment_count;
        Vector3[] points = cable.Points;

        int idx = 0;
        for (int j = 0; j < count; j++)
        {
            int ib = Mathf.Clamp(Mathf.RoundToInt((j + 1f) / (count + 1f) * usek), 0, usek - 1);
            Vector3 stred = points[ib];
            Vector3 rad = Kolmo(current_vector[ib].normalized);

            for (int k = 0; k < radii.Length; k++)
                NakresliCaru(lines[idx++], stred + rad * radii[k]);
        }
    }

    // Test (menu komponenty): porovná výpočet se vzorcem pro přímý vodič. Vyžaduje narovnaný vodič.
    [ContextMenu("Test: B ve vzdálenosti 0,1 m od středu")]
    void Test()
    {
        float r = 0.1f;
        Vector3 a = cable.control_points[0].position;
        Vector3 b = cable.control_points[cable.control_points.Length - 1].position;
        Vector3 bod = 0.5f * (a + b) + Kolmo((b - a).normalized) * r;

        Vector3 B = Field(bod);
        float L = Vector3.Distance(a, b);
        float analyticky = 2f * MU0_OVER_4PI * Mathf.Abs(current) / r
                           * (L / 2f) / Mathf.Sqrt(r * r + L * L / 4f);

        Debug.Log($"|B| = {B.magnitude * 1e6f:F2} µT, analyticky {analyticky * 1e6f:F2} µT, směr B = {B.normalized}");
    }

    // Test (menu komponenty): vypíše, zda se čára uzavře a jak se mění její vzdálenost od vodiče.
    [ContextMenu("Test: uzavře se čára?")]
    void TestUzavreni()
    {
        Vector3 a = cable.control_points[0].position;
        Vector3 b = cable.control_points[cable.control_points.Length - 1].position;
        Vector3 osa = (b - a).normalized;
        Vector3 start = 0.5f * (a + b) + Kolmo(osa) * 0.2f;

        int n = Trace(start);
        float rMin = float.MaxValue;
        float rMax = 0f;
        for (int i = 0; i < n; i++)
        {
            float r = Vector3.Cross(buf[i] - a, osa).magnitude;
            rMin = Mathf.Min(rMin, r);
            rMax = Mathf.Max(rMax, r);
        }

        bool uzavrena = (buf[n - 1] - buf[0]).sqrMagnitude < 1e-8f;
        Debug.Log($"{integrator}: {n} bodů, uzavřena: {uzavrena}, poloměr {rMin:F4} až {rMax:F4} m");
    }

    // Tlačítka v místnosti: zvýšení a snížení proudu o 1 A.
    public void PlusCurrent () 
    {
        current ++;   
    }

    public void MinusCurrent()
    {
        current --;
    }
}