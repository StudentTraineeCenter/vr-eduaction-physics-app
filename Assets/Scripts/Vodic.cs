// Odvozeno z OptimizedRopesAndCables (c) 2024 Ali Rasheed, MIT. 
using System;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Vodic : MonoBehaviour
{
    [Header("Body vodiče")]
    public Transform startPoint;
    public Transform endPoint;
    [Tooltip("Volitelné: úchyt, kterým vodič prohneš. Křivka jím prochází. Prázdné = rovný vodič.")]
    public Transform stredniUchyt;

    [Header("Diskretizace (měnit jen před spuštěním)")]
    [Range(4, 64)] public int usekuVodice = 24;

    [Header("Detekce změny")]
    public float minZmena = 0.002f;   // m; menší pohyb ignorujeme (šum ruky)

    public event Action OnShapeChanged;
    public Vector3[] Body { get; private set; }   // usekuVodice + 1 bodů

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
    }

    // LateUpdate: úchyty se už pohnuly v tomto snímku
    void LateUpdate()
    {
        Vector3 a = startPoint.position;
        Vector3 b = endPoint.position;
        Vector3 m = stredniUchyt != null ? stredniUchyt.position : 0.5f * (a + b);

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
        // Kvadratická Bézierova křivka prochází bodem m pro t = 0,5, když c = 2m − (a+b)/2
        Vector3 c = 2f * m - 0.5f * (a + b);

        for (int i = 0; i <= usekuVodice; i++)
        {
            float t = i / (float)usekuVodice;
            float u = 1f - t;
            Body[i] = u * u * a + 2f * u * t * c + t * t * b;
        }

        lr.SetPositions(Body);
    }
}