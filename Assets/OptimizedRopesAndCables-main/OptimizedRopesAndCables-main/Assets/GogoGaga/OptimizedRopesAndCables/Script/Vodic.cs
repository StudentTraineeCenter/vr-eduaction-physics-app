// Odvozeno z OptimizedRopesAndCables (c) 2024 Ali Rasheed, MIT. Licenci přibal k projektu.
using System;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Rope : MonoBehaviour
{
    [Header("Body vodiče")]
    public Transform startPoint;
    public Transform endPoint;
    [Tooltip("Volitelné: úchyt, kterým vodič prohneš. Křivka jím prochází. Prázdné = rovný vodič.")]
    public Transform stredniUchyt;

    [Header("Diskretizace (měnit jen před spuštěním)")]
    [Range(4, 64)] public int usekuVodice = 24;

    [Header("Pole")]
    public float lambda = 1f;        // lineární hustota náboje, relativní jednotky
    public float zjemneni = 0.05f;   // ε; má být alespoň ~ polovina délky úseku

    [Header("Detekce změny")]
    public float minZmena = 0.002f;  // m; menší pohyb ignorujeme (šum ruky)

    public event Action OnShapeChanged;

    public Vector3[] Body { get; private set; }     // usekuVodice + 1 bodů
    public Vector3[] Zdroje { get; private set; }   // středy úseků = polohy bodových nábojů

    float[] ds;                                     // délky úseků
    LineRenderer lr;
    Vector3 prevA, prevB, prevM;
    bool prvni = true;

    void Awake()
    {
        if (startPoint == null || endPoint == null)
        {
            Debug.LogWarning("Vodic: chybí startPoint nebo endPoint.", this);
            enabled = false;
            return;
        }

        lr = GetComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.positionCount = usekuVodice + 1;

        Body = new Vector3[usekuVodice + 1];
        Zdroje = new Vector3[usekuVodice];
        ds = new float[usekuVodice];
    }

    // LateUpdate: úchyty se už pohnuly v tomto snímku
    void LateUpdate()
    {
        Vector3 a = startPoint.position;
        Vector3 b = endPoint.position;
        Vector3 m = stredniUchyt != null ? stredniUchyt.position : 0.5f * (a + b);

        // porovnáváme s poslední ZPRACOVANOU polohou, takže pomalý tah se nezasekne
        float eps2 = minZmena * minZmena;
        bool zmena = prvni
            || (a - prevA).sqrMagnitude > eps2
            || (b - prevB).sqrMagnitude > eps2
            || (m - prevM).sqrMagnitude > eps2;
        if (!zmena) return;

        prevA = a; prevB = b; prevM = m; prvni = false;
        Prepocitej(a, b, m);
        OnShapeChanged?.Invoke();
    }

    void Prepocitej(Vector3 a, Vector3 b, Vector3 m)
    {
        // Kvadratická Bézierova křivka prochází bodem m pro t = 0,5, když řídicí bod c = 2m − (a+b)/2
        Vector3 c = 2f * m - 0.5f * (a + b);

        for (int i = 0; i <= usekuVodice; i++)
        {
            float t = i / (float)usekuVodice;
            float u = 1f - t;
            Body[i] = u * u * a + 2f * u * t * c + t * t * b;
        }

        for (int i = 0; i < usekuVodice; i++)
        {
            Zdroje[i] = 0.5f * (Body[i] + Body[i + 1]);
            ds[i] = (Body[i + 1] - Body[i]).magnitude;
        }

        lr.SetPositions(Body);
    }

    // Superpozice: úsek = bodový náboj dq = λ·ds; E = Σ dq · r / (|r|² + ε²)^{3/2}
    // Chybí faktor 1/(4π ε₀) → relativní jednotky (k = 1)
    public Vector3 Pole(Vector3 p)
    {
        Vector3 E = Vector3.zero;
        for (int i = 0; i < usekuVodice; i++)
        {
            Vector3 r = p - Zdroje[i];
            float d2 = r.sqrMagnitude + zjemneni * zjemneni;
            E += lambda * ds[i] * r / (d2 * Mathf.Sqrt(d2));
        }
        return E;
    }
}