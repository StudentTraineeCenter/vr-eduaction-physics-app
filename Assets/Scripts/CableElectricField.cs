using System;
using UnityEngine;

public class ElectricField : MonoBehaviour
{
    public enum Integrator {Euler, RK4}

    [Header("Cable")]
    public CableGuide cable;
    [Tooltip("Current in A. Positive flows from the first attachment point to the last.")]
    public float current = 10f;

    [Header("Fieldlines")]
    [Range(1, 6)] public int count = 3;
    public float[] radii = {0.1f, 0.2f, 0.3f};

    [Header("Integration")]
    public Integrator integrator = Integrator.RK4;
    public int max_steps = 300;

    Vector3[] sources;
    Vector3[] current_vector;
    Vector3[] buf;
    bool done;

    void Awake()
    {
        if (cable = null)
        {
            Debug.LogWarning("Magnetické pole: chybí odkaz na vodič.");
            enabled = false;
            return;
        }

        int segment = cable.segment_count;
        sources = new Vector3[segment];
        current_vector = new Vector3[segment];
        buf = new Vector3[max_steps + 2];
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
        Vector3[] points = cable.Points;
        for (int i = 0; i < sources.Length; i++)
        {
            sources[i] = 0.5f * (points[i] + points[i+1]);
            current_vector[i] = points[i+1] - points[i];
        }
        done = true;
    }

    void OawGizmos()
    {
        if (!done) 
            return;
        Gizmos.color = Color.yellow;
        for (int i = 0; i < sources.Length; i++)
        {
            Gizmos.DrawSphere(sources[i], 0.01f);
            Gizmos.DrawRay(sources[i], current_vector[i]);
        }
    }
}