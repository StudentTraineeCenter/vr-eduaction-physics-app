using UnityEngine;

// Vypočítává magnetické indukční čáry kolem zakřiveného vodiče proudem pomocí integrálu Biot-Savart.
public class CableElectricField : MonoBehaviour
{
    public enum Integrator {Euler, RK4}

    [Header("Cable")]
    public CableGuide cable;
    [Min(0f)]
    [Tooltip("Current in A. Flows from the first attachment point to the last.")]
    public float current = 10f;

    [Header("Field lines")]
    [Range(1, 8)] public int count = 3;
    public float[] radii = {0.1f, 0.2f, 0.3f};

    [Header("Integration")]
    public Integrator integrator = Integrator.RK4;
    public int max_steps = 300;
    public float step_factor = 0.15f;    // krok = faktor · vzdálenost od vodiče
    public float step_min = 0.005f;      // m
    public float step_max = 0.05f;       // m
    public float range = 1f;

    [Header("Design")]
    public Material material;
    public float line_width = 0.01f;
    public float reference_distance = 0.1f;                 // zde je čára nejsilnější barvy
    public Color32 weak = new Color32(51, 102, 255, 255);    // RGB (51, 102, 255)
    public Color32 strong = new Color32(255, 64, 0, 255);

    const float MU0_OVER_4PI = 1e-7f;
    const float MIN_DISTANCE = 0.01f;

    Vector3[] sources;
    Vector3[] current_vector;
    Vector3[] buf;
    LineRenderer[] lines;
    bool done;
    float prev_current;

    void OnValidate()
    {
        current = Mathf.Max(0f, current);
    }

    void Awake()
    {
        current = Mathf.Max(0f, current);

        if (cable == null)
        {
            Debug.LogWarning("Magnetické Field: chybí odkaz na vodič.");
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
            lines[i] = lr;
        }
        prev_current = current;
    }

    void Start()
    {
        RecomputeSources();
    }

    void Update()
    {
        current = Mathf.Max(0f, current);

        // změna currentu (např. posuvníkem) mění barvu čar, tvar ne
        if (done && !Mathf.Approximately(current, prev_current))
        {
            prev_current = current;
            PrepocitejCary();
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
        PrepocitejCary();
    }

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

    // Biot–Savart: B = (μ₀/4π) · I · Σ (r × dl) / |r|³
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

    static Vector3 Kolmo(Vector3 t)
    {
        Vector3 k = Vector3.Cross(t, Vector3.up);
        if (k.sqrMagnitude < 0.01f) k = Vector3.Cross(t, Vector3.right);
        return k.normalized;
    }

    [ContextMenu("Test: r = 0.1m")]
    void TestField()
    {
        float r = 0.1f;
        Vector3 a = cable.control_points[0].position;
        Vector3 b = cable.control_points[cable.control_points.Length - 1].position;
        Vector3 point = 0.5f * (a+b) + Kolmo((b - a).normalized)*r;

        Vector3 B = Field(point);
        float l = Vector3.Distance(a, b);
        float analytic = 2f * MU0_OVER_4PI * Mathf.Abs(current) / r
                         * (l / 2f) / Mathf.Sqrt(r * r + l * l / 4f);

        Debug.Log($"|B| = {B.magnitude * 1e6f:F2} µT, analyticky {analytic * 1e6f:F2} µT, směr B = {B.normalized}");
    }

    Vector3 Direction(Vector3 p)
    {
        Vector3 B = Field(p);
        float m = B.magnitude;
        return m > 1e-12f ? B / m : Vector3.zero;
    }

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

    Vector3 Step(Vector3 p, float h)
    {
        if (integrator == Integrator.Euler)
            return p + h * Direction(p);

        return KrokRK4(p, h);
    }

    Vector3 KrokRK4(Vector3 p, float h)
    {
        Vector3 k1 = Direction(p);
        Vector3 k2 = Direction(p + 0.5f * h * k1);
        Vector3 k3 = Direction(p + 0.5f * h * k2);
        Vector3 k4 = Direction(p + h * k3);
        return p + (h / 6f) * (k1 + 2f * k2 + 2f * k3 + k4);
    }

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
            if (dalsi == p) break;               // nulové Field
            p = dalsi;
            buf[n++] = p;

            // uzavřená smyčka: vrátili jsme se na začátek
            if (k > 8 && (p - start).sqrMagnitude < h * h)
            {
                buf[n - 1] = start;
                break;
            }
        }
        return n;
    }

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

    [ContextMenu("Test: B ve vzdálenosti 0,1 m od středu")]
    void Test()
    {
        float r = 0.1f;
        Vector3 a = cable.control_points[0].position;
        Vector3 b = cable.control_points[cable.control_points.Length - 1].position;
        Vector3 bod = 0.5f * (a + b) + Kolmo((b - a).normalized) * r;

        Vector3 B = Field(bod);
        float L = Vector3.Distance(a, b);
        // rovný úsek délky L, bod uprostřed ve vzdálenosti r:
        // B = (μ₀I / 2πr) · (L/2) / √(r² + L²/4)
        float analyticky = 2f * MU0_OVER_4PI * Mathf.Abs(current) / r
                           * (L / 2f) / Mathf.Sqrt(r * r + L * L / 4f);

        Debug.Log($"|B| = {B.magnitude * 1e6f:F2} µT, analyticky {analyticky * 1e6f:F2} µT, směr B = {B.normalized}");
    }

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

    public void PlusCurrent () 
    {
        current ++;   
    }

    public void MinusCurrent()
    {
        current --;
    }
}