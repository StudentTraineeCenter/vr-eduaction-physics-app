using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Generuje a průběžně aktualizuje LineRenderer siločary, šipky směru a vazbu nábojů na UI.
public class Field_Lines : MonoBehaviour
{
    [Header("Charges")]
    public Transform[] charge_point;
    public float[] charge_value;

    [Header("Line Settings")]
    public Material line_material;
    public Color start_line_color = Color.red;
    public Color end_line_color = Color.blue;
    public float line_width = 0.015f;
    public bool loop;
    public GameObject arrow_prefab;

    [Header("Forcelines Settings")]
    public int lines_per_charge = 8;
    public float start_radius = 0.15f;
    public float step_lenght = 0.05f;
    public int max_steps = 150;
    public float stop_distance = 0.1f;
    public int layers = 4;

    readonly List<Transform> arrows = new List<Transform>();
    readonly List<LineRenderer> lines = new List<LineRenderer>();
    readonly List<int> sourceIdx = new List<int>();
    readonly List<Vector3> offsets = new List<Vector3>();
    Vector3[] buffer;
    Vector3[] last_pos;
    public bool active;
    bool dirty = true;

    [SerializeField] private Field field;

    void Awake()
    {
        if (field == null)
            field = GetComponent<Field>();

        last_pos = charge_point == null
            ? Array.Empty<Vector3>()
            : new Vector3[charge_point.Length];

        if (charge_point == null) return;
        for (int i = 0; i < charge_point.Length; i++)
            if (charge_point[i] != null)
                AttachChargeSelection(charge_point[i]);
    }

    public void SetFieldVisible(bool on)
    {
        active = on;
        for (int i = 0; i < lines.Count; i++)
            if (lines[i] != null) lines[i].enabled = on;
        if (on) dirty = true;
    }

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
                arrows.Add(Instantiate(arrow_prefab, transform).transform);
            }
        }
        Rebuild();
    }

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

    public void Rebuild()
    {
        // Každá siločára se sleduje od kladného náboje a zastaví u záporného nebo slabého pole.
        bool baseLoop = loop && (field == null || field.loop);

        for (int i = 0; i < lines.Count; i++)
        {
            if (charge_point[sourceIdx[i]] == null)
                continue;

            Vector3 start = charge_point[sourceIdx[i]].position + offsets[i];
            int n = Field.Trace(start, charge_point, charge_value, buffer, step_lenght, stop_distance, out bool stoppedByWeakField);
            lines[i].positionCount = n;
            for (int point = 0; point < n; point++)
                lines[i].SetPosition(point, buffer[point]);
            lines[i].loop = baseLoop && !stoppedByWeakField;
            arrows[i].gameObject.SetActive(active && n > 1);
            if (n > 1)
            {
                int m = Mathf.Min(6, n - 2);
                arrows[i].SetPositionAndRotation(buffer[m], Quaternion.LookRotation(buffer[m + 1] - buffer[m]));
            }
        }
    }

    private void ClearLines()
    {
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i] != null)
                Destroy(lines[i].gameObject);
        }
    
        lines.Clear();
        sourceIdx.Clear();
        offsets.Clear();
    }

    public void AddCharge(Transform point, float value)
    {
        int n = charge_point == null ? 0 : charge_point.Length;
        Array.Resize(ref charge_point, n + 1);
        Array.Resize(ref charge_value, n + 1);
        charge_point[n] = point;
        charge_value[n] = value;

        AttachChargeSelection(point);
        ClearLines();   // lines.Count = 0 → Update zavolá CreateLine() místo Rebuild()
        dirty = true;
    }

    void AttachChargeSelection(Transform point)
    {
        ChargeSelection selection = point.GetComponent<ChargeSelection>();
        if (selection == null)
            selection = point.gameObject.AddComponent<ChargeSelection>();
        selection.Initialize(this);
    }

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

    public void RefreshLines()
    {
        ClearLines();
        dirty = true;
    }

}