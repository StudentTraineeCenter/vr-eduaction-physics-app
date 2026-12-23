// Derived from OptimizedRopesAndCables (c) 2024 Ali Rasheed, MIT. See the bundled LICENSE.
using System;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(LineRenderer))]
public class CableGuide : MonoBehaviour
{
    [Header("Control points (ordered along the cable; current flows from first to last)")]
    public Transform[] control_points;

    [Header("Curve resolution (change only before play)")]
    [Range(2, 32)] public int segment_divisions = 8;

    [Header("Change detection")]
    public float change_threshold = 0.002f;

    public event Action OnShapeChanged;
    public Vector3[] Points { get; private set; }
    public int segment_count => control_points == null
        ? 0
        : Mathf.Max(0, (control_points.Length - 1) * segment_divisions);

    LineRenderer line_renderer;
    Vector3[] current_positions;
    Vector3[] previous_positions;
    bool first_update = true;
    bool configuration_warning_logged;

    void Awake()
    {
        if (control_points == null || control_points.Length < 2)
        {
            Debug.LogWarning("CableGuide requires at least two control points.", this);
            enabled = false;
            return;
        }

        for (int point_index = 0; point_index < control_points.Length; point_index++)
        {
            if (control_points[point_index] == null)
            {
                Debug.LogWarning("CableGuide control point " + point_index + " is not assigned.", this);
                enabled = false;
                return;
            }
        }

        line_renderer = GetComponent<LineRenderer>();
        line_renderer.useWorldSpace = true;
        Points = new Vector3[segment_count + 1];
        line_renderer.positionCount = Points.Length;
        current_positions = new Vector3[control_points.Length];
        previous_positions = new Vector3[control_points.Length];
    }

    void LateUpdate()
    {
        if (!EnsureBuffers()) return;

        float squared_threshold = change_threshold * change_threshold;
        bool has_changed = first_update;

        for (int point_index = 0; point_index < current_positions.Length; point_index++)
        {
            current_positions[point_index] = control_points[point_index].position;
            if ((current_positions[point_index] - previous_positions[point_index]).sqrMagnitude > squared_threshold)
                has_changed = true;
        }

        if (!has_changed) return;

        Array.Copy(current_positions, previous_positions, current_positions.Length);
        first_update = false;
        RecalculatePoints();
        OnShapeChanged?.Invoke();
    }

    bool EnsureBuffers()
    {
        if (control_points == null || control_points.Length < 2)
        {
            LogInvalidConfiguration("CableGuide requires at least two control points.");
            return false;
        }

        for (int point_index = 0; point_index < control_points.Length; point_index++)
        {
            if (control_points[point_index] == null)
            {
                LogInvalidConfiguration("CableGuide control point " + point_index + " is not assigned.");
                return false;
            }
        }

        configuration_warning_logged = false;
        int expected_point_count = segment_count + 1;
        if (current_positions != null &&
            current_positions.Length == control_points.Length &&
            previous_positions != null &&
            previous_positions.Length == control_points.Length &&
            Points != null &&
            Points.Length == expected_point_count)
            return true;

        current_positions = new Vector3[control_points.Length];
        previous_positions = new Vector3[control_points.Length];
        Points = new Vector3[expected_point_count];
        line_renderer.positionCount = expected_point_count;
        first_update = true;
        return true;
    }

    void LogInvalidConfiguration(string message)
    {
        if (configuration_warning_logged) return;

        Debug.LogWarning(message, this);
        configuration_warning_logged = true;
    }

    void RecalculatePoints()
    {
        int point_count = current_positions.Length;
        int point_index = 0;
        for (int section_index = 0; section_index < point_count - 1; section_index++)
        {
            // Repeat endpoint positions so the curve starts and ends at the first and last control points.
            Vector3 previous_point = current_positions[Mathf.Max(section_index - 1, 0)];
            Vector3 start_point = current_positions[section_index];
            Vector3 end_point = current_positions[section_index + 1];
            Vector3 next_point = current_positions[Mathf.Min(section_index + 2, point_count - 1)];

            for (int division_index = 0; division_index < segment_divisions; division_index++)
            {
                float curve_factor = division_index / (float)segment_divisions;
                Points[point_index++] = CatmullRom(
                    previous_point,
                    start_point,
                    end_point,
                    next_point,
                    curve_factor);
            }
        }

        Points[point_index] = current_positions[point_count - 1];
        line_renderer.SetPositions(Points);
    }

    static Vector3 CatmullRom(
        Vector3 previous_point,
        Vector3 start_point,
        Vector3 end_point,
        Vector3 next_point,
        float curve_factor)
    {
        float squared_factor = curve_factor * curve_factor;
        float cubed_factor = squared_factor * curve_factor;

        return 0.5f * (2f * start_point
            + (-previous_point + end_point) * curve_factor
            + (2f * previous_point - 5f * start_point + 4f * end_point - next_point) * squared_factor
            + (-previous_point + 3f * start_point - 3f * end_point + next_point) * cubed_factor);
    }
}