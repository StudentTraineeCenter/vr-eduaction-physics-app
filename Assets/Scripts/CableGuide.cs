// Derived from OptimizedRopesAndCables (c) 2024 Ali Rasheed, MIT. See LICENSE-OptimizedRopesAndCables.txt.
// Tvar ohebného vodiče: proloží řídicími body (úchopy) hladkou křivku Catmull–Rom a vykreslí ji.
// Hlídá, aby se sousední úchopy od sebe nevzdálily a aby měl kabel stálou délku.
// Úchopy, které uživatel nedrží, vrací zpět na kabel.
// Při změně tvaru to oznámí událostí OnShapeChanged (využívá ji CableElectricField).

using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[ExecuteAlways]
[RequireComponent(typeof(LineRenderer))]
public class CableGuide : MonoBehaviour
{
    // Úchopy v pořadí od jednoho konce kabelu k druhému.
    [Header("Control points (adjacent points cannot exceed their initial spacing)")]
    public Transform[] control_points;

    // Na kolik úseček se rozdělí část křivky mezi dvěma úchopy.
    [Header("Curve resolution (change only before play)")]
    [Range(2, 32)] public int segment_divisions = 8;

    // Menší posun úchopu (m) se za změnu nepovažuje.
    [Header("Change detection")]
    public float change_threshold = 0.002f;

    [Header("Length constraint")]
    [Min(0f)]
    [Tooltip("Cable length in world units. Set to 0 to use the cable's length at startup.")]
    public float target_length;

    // Návrat puštěných úchopů: rychlost roste se vzdáleností od kabelu (1/s) až po maximum (m/s).
    [Header("Grip return")]
    [Min(0f)] public float return_speed = 8f;
    [Min(0f)] public float max_return_speed = 3f;

    // Vyvolá se po každém přepočtu tvaru.
    public event Action OnShapeChanged;

    // Body výsledné křivky ve světových souřadnicích.
    public Vector3[] Points { get; private set; }

    // Počet úseček křivky.
    public int segment_count => control_points == null
        ? 0
        : Mathf.Max(0, (control_points.Length - 1) * segment_divisions);

    LineRenderer line_renderer;
    Vector3[] current_positions;
    Vector3[] previous_positions;

    // Skutečné polohy úchopů při posledním přepočtu. Křivka se od nich může lišit (omezení délky),
    // proto se pohyb pozná podle nich, ne podle previous_positions.
    Vector3[] previous_grip_positions;

    // Vektor od úchopu k jeho místu na kabelu, platný k poslednímu přepočtu.
    Vector3[] grip_gaps;
    Rigidbody[] grip_bodies;
    XRBaseInteractable[] grip_interactables;
    bool[] moved_control_points;

    // Největší dovolené vzdálenosti sousedních úchopů (podle rozložení na začátku).
    float[] max_control_point_distances;

    // Vyhnutí jednotlivých úchopů od přímky mezi konci; jeho zvětšováním se dorovnává délka.
    Vector3[] length_offsets;
    Vector3[] candidate_points;
    Vector3 start_anchor_position;
    Vector3 end_anchor_position;
    float previous_target_length;
    bool first_update = true;
    bool configuration_warning_logged;
    bool length_warning_logged;

    // Zkontroluje úchopy, připraví pole a zapamatuje výchozí rozestupy a délku.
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
        previous_grip_positions = new Vector3[control_points.Length];
        moved_control_points = new bool[control_points.Length];
        max_control_point_distances = new float[control_points.Length - 1];
        length_offsets = new Vector3[control_points.Length];
        candidate_points = new Vector3[Points.Length];
        for (int i = 0; i < control_points.Length; i++)
            current_positions[i] = control_points[i].position;
        CaptureControlPointDistances();
        CaptureGrips();
        if (target_length <= 0f)
            target_length = MeasureSplineLength(current_positions);
        previous_target_length = target_length;
    }

    void OnValidate()
    {
        target_length = Mathf.Max(0f, target_length);
    }

    // Po pohybu úchopů omezí jejich vzdálenosti a přepočítá křivku.
    void LateUpdate()
    {
        if (!EnsureBuffers()) return;

        float squared_threshold = change_threshold * change_threshold;
        bool has_changed = first_update;

        for (int point_index = 0; point_index < current_positions.Length; point_index++)
        {
            current_positions[point_index] = control_points[point_index].position;
            moved_control_points[point_index] =
                (current_positions[point_index] - previous_positions[point_index]).sqrMagnitude > squared_threshold;
            if ((current_positions[point_index] - previous_grip_positions[point_index]).sqrMagnitude > squared_threshold)
                has_changed = true;
        }

        if (!Mathf.Approximately(target_length, previous_target_length))
        {
            previous_target_length = target_length;
            has_changed = true;
        }

        if (!has_changed) return;

        first_update = false;
        Array.Copy(current_positions, previous_grip_positions, current_positions.Length);
        ConstrainControlPointDistances();
        RecalculatePoints();
        Array.Copy(current_positions, previous_positions, current_positions.Length);
        for (int i = 0; i < grip_gaps.Length; i++)
            grip_gaps[i] = current_positions[i] - previous_grip_positions[i];
        OnShapeChanged?.Invoke();
    }

    // Vrací puštěné úchopy na kabel. Mění jen rychlost, takže je dál zastaví podlaha i předměty.
    void FixedUpdate()
    {
        if (grip_gaps == null) return;

        for (int i = 0; i < grip_gaps.Length; i++)
        {
            Rigidbody body = grip_bodies[i];
            if (body == null || body.isKinematic) continue;
            if (grip_interactables[i] != null && grip_interactables[i].isSelected) continue;

            float distance = grip_gaps[i].magnitude;
            if (distance <= change_threshold) continue;

            // Doplní se jen chybějící rychlost směrem ke kabelu; pohyb do stran a pád zůstávají.
            Vector3 direction = grip_gaps[i] / distance;
            float wanted = Mathf.Min(distance * return_speed, max_return_speed);
            float missing = wanted - Vector3.Dot(body.linearVelocity, direction);
            if (missing > 0f)
                body.linearVelocity += direction * missing;
        }
    }

    // Ověří nastavení a po změně počtu úchopů nebo dělení znovu vytvoří pole.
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
            previous_grip_positions != null &&
            previous_grip_positions.Length == control_points.Length &&
            grip_gaps != null &&
            grip_gaps.Length == control_points.Length &&
            moved_control_points != null &&
            moved_control_points.Length == control_points.Length &&
            max_control_point_distances != null &&
            max_control_point_distances.Length == control_points.Length - 1 &&
            length_offsets != null &&
            length_offsets.Length == control_points.Length &&
            candidate_points != null &&
            candidate_points.Length == expected_point_count &&
            Points != null &&
            Points.Length == expected_point_count)
            return true;

        current_positions = new Vector3[control_points.Length];
        previous_positions = new Vector3[control_points.Length];
        previous_grip_positions = new Vector3[control_points.Length];
        moved_control_points = new bool[control_points.Length];
        max_control_point_distances = new float[control_points.Length - 1];
        length_offsets = new Vector3[control_points.Length];
        Points = new Vector3[expected_point_count];
        candidate_points = new Vector3[expected_point_count];
        line_renderer.positionCount = expected_point_count;
        first_update = true;
        CaptureControlPointDistances();
        CaptureGrips();
        return true;
    }

    // Uloží současné rozestupy úchopů jako maximální.
    void CaptureControlPointDistances()
    {
        for (int i = 0; i < max_control_point_distances.Length; i++)
            max_control_point_distances[i] = Vector3.Distance(control_points[i].position, control_points[i + 1].position);
    }

    // Najde u úchopů fyzikální těleso a komponentu pro uchopení.
    void CaptureGrips()
    {
        grip_gaps = new Vector3[control_points.Length];
        grip_bodies = new Rigidbody[control_points.Length];
        grip_interactables = new XRBaseInteractable[control_points.Length];
        for (int i = 0; i < control_points.Length; i++)
        {
            grip_bodies[i] = control_points[i].GetComponent<Rigidbody>();
            grip_interactables[i] = control_points[i].GetComponent<XRBaseInteractable>();
        }
    }

    // Přitáhne body křivky, které jsou od sebe dál, než je dovoleno. Opravuje hlavně ten,
    // kterým uživatel pohnul; v několika průchodech, protože oprava ovlivní sousedy.
    void ConstrainControlPointDistances()
    {
        int iteration_count = current_positions.Length * 4;

        for (int iteration = 0; iteration < iteration_count; iteration++)
        {
            bool correctedThisIteration = false;

            for (int i = 0; i < max_control_point_distances.Length; i++)
            {
                Vector3 delta = current_positions[i + 1] - current_positions[i];
                float distance = delta.magnitude;
                float maxDistance = max_control_point_distances[i];
                if (distance <= maxDistance + 0.0001f || distance <= 0.0001f)
                    continue;

                float correctionFactor = (distance - maxDistance) / distance;
                bool leftMoved = moved_control_points[i];
                bool rightMoved = moved_control_points[i + 1];
                if (leftMoved && !rightMoved)
                {
                    current_positions[i] += delta * correctionFactor;
                }
                else if (rightMoved && !leftMoved)
                {
                    current_positions[i + 1] -= delta * correctionFactor;
                }
                else
                {
                    Vector3 correction = delta * (correctionFactor * 0.5f);
                    current_positions[i] += correction;
                    current_positions[i + 1] -= correction;
                }
                correctedThisIteration = true;
            }

            if (!correctedThisIteration)
                break;
        }
    }

    // Varování o špatném nastavení vypíše jen jednou.
    void LogInvalidConfiguration(string message)
    {
        if (configuration_warning_logged) return;

        Debug.LogWarning(message, this);
        configuration_warning_logged = true;
    }

    // Spočítá křivku se zadanou délkou a zapíše ji do LineRendereru.
    void RecalculatePoints()
    {
        int control_point_count = current_positions.Length;
        start_anchor_position = current_positions[0];
        end_anchor_position = current_positions[control_point_count - 1];
        Vector3 anchor_delta = end_anchor_position - start_anchor_position;
        float anchor_distance = anchor_delta.magnitude;
        float constrained_length = Mathf.Max(target_length, anchor_distance);

        bool targetTooShort = target_length < anchor_distance;
        if (targetTooShort && !length_warning_logged)
        {
            Debug.LogError("CableGuide target_length cannot be shorter than the current distance between its endpoints.", this);
            length_warning_logged = true;
        }

        Vector3 axis = anchor_distance > 0.0001f ? anchor_delta / anchor_distance : Vector3.zero;
        bool hasPerpendicularOffset = false;
        for (int i = 0; i < control_point_count; i++)
        {
            float t = i / (float)(control_point_count - 1);
            Vector3 baseline = Vector3.Lerp(start_anchor_position, end_anchor_position, t);
            length_offsets[i] = current_positions[i] - baseline;
            if (i > 0 && i < control_point_count - 1 &&
                Vector3.ProjectOnPlane(length_offsets[i], axis).sqrMagnitude > 0.000001f)
                hasPerpendicularOffset = true;
        }

        if (!hasPerpendicularOffset && constrained_length > anchor_distance + 0.0001f && control_point_count > 2)
            AddFallbackSag(axis, constrained_length);

        // Hledání měřítka vyhnutí: nejdřív se zdvojnásobováním najde dost dlouhá křivka,
        // pak se půlením intervalu doladí na target_length.
        float baseLength = BuildSpline(0f, candidate_points);
        float low = 0f;
        float high = 1f;
        float highLength = BuildSpline(high, candidate_points);
        bool targetReached = constrained_length <= baseLength + 0.0001f;
        if (targetReached)
            high = 0f;

        if (!targetReached && highLength < constrained_length)
        {
            low = high;
            for (int i = 0; i < 24 && highLength < constrained_length; i++)
            {
                high *= 2f;
                highLength = BuildSpline(high, candidate_points);
                if (highLength < constrained_length)
                    low = high;
            }
        }

        if (!targetReached && highLength >= constrained_length)
        {
            targetReached = true;
            for (int i = 0; i < 24; i++)
            {
                float scale = (low + high) * 0.5f;
                if (BuildSpline(scale, candidate_points) < constrained_length)
                    low = scale;
                else
                    high = scale;
            }
        }
        else if (!targetReached)
        {
            if (!targetTooShort && !length_warning_logged)
            {
                Debug.LogError("CableGuide cannot reach target_length with the current endpoint spacing and control points.", this);
                length_warning_logged = true;
            }
            high = low;
        }

        if (targetReached && !targetTooShort)
            length_warning_logged = false;

        ApplyConstrainedControlPoints(high);
        BuildSpline(high, Points);
        line_renderer.SetPositions(Points);
    }

    // Uloží upravené polohy vnitřních bodů křivky (úchopy ve scéně k nim vrací FixedUpdate).
    void ApplyConstrainedControlPoints(float offsetScale)
    {
        for (int i = 1; i < current_positions.Length - 1; i++)
        {
            Vector3 position = GetConstrainedControlPoint(i, offsetScale);
            current_positions[i] = position;
        }
    }

    // Rovný kabel, který má být delší, prověsí ve směru gravitace.
    void AddFallbackSag(Vector3 axis, float length)
    {
        Vector3 gravityDirection = Physics.gravity.sqrMagnitude > 0.000001f
            ? Physics.gravity.normalized
            : Vector3.down;
        Vector3 sagDirection = Vector3.ProjectOnPlane(gravityDirection, axis);

        if (sagDirection.sqrMagnitude < 0.000001f)
        {
            Vector3 reference = Mathf.Abs(Vector3.Dot(axis, Vector3.right)) < 0.9f
                ? Vector3.right
                : Vector3.forward;
            sagDirection = Vector3.Cross(axis, reference);
        }

        sagDirection.Normalize();
        float amplitude = Mathf.Max(length, 0.1f) * 0.5f;

        for (int i = 1; i < length_offsets.Length - 1; i++)
        {
            float t = i / (float)(length_offsets.Length - 1);
            length_offsets[i] += sagDirection * amplitude * Mathf.Sin(Mathf.PI * t);
        }
    }

    // Délka křivky proložené zadanými body.
    float MeasureSplineLength(Vector3[] positions)
    {
        float length = 0f;
        Vector3 previous = positions[0];

        for (int section_index = 0; section_index < positions.Length - 1; section_index++)
        {
            Vector3 previous_point = positions[Mathf.Max(section_index - 1, 0)];
            Vector3 start_point = positions[section_index];
            Vector3 end_point = positions[section_index + 1];
            Vector3 next_point = positions[Mathf.Min(section_index + 2, positions.Length - 1)];

            for (int division_index = 1; division_index <= segment_divisions; division_index++)
            {
                float curve_factor = division_index / (float)segment_divisions;
                Vector3 point = CatmullRom(
                    previous_point,
                    start_point,
                    end_point,
                    next_point,
                    curve_factor);
                length += Vector3.Distance(previous, point);
                previous = point;
            }
        }

        return length;
    }

    // Sestaví body křivky při daném měřítku vyhnutí a vrátí její délku.
    float BuildSpline(float offsetScale, Vector3[] destination)
    {
        int control_point_count = current_positions.Length;
        int point_index = 0;

        for (int section_index = 0; section_index < control_point_count - 1; section_index++)
        {
            Vector3 previous_point = GetConstrainedControlPoint(Mathf.Max(section_index - 1, 0), offsetScale);
            Vector3 start_point = GetConstrainedControlPoint(section_index, offsetScale);
            Vector3 end_point = GetConstrainedControlPoint(section_index + 1, offsetScale);
            Vector3 next_point = GetConstrainedControlPoint(
                Mathf.Min(section_index + 2, control_point_count - 1),
                offsetScale);

            for (int division_index = 0; division_index < segment_divisions; division_index++)
            {
                float curve_factor = division_index / (float)segment_divisions;
                destination[point_index++] = CatmullRom(
                    previous_point,
                    start_point,
                    end_point,
                    next_point,
                    curve_factor);
            }
        }

        destination[point_index] = end_anchor_position;

        float length = 0f;
        for (int i = 1; i < destination.Length; i++)
            length += Vector3.Distance(destination[i - 1], destination[i]);

        return length;
    }

    // Poloha úchopu: konce jsou pevné, vnitřní body se vyhýbají podle offsetScale.
    Vector3 GetConstrainedControlPoint(int index, float offsetScale)
    {
        if (index == 0)
            return start_anchor_position;
        if (index == current_positions.Length - 1)
            return end_anchor_position;

        float t = index / (float)(current_positions.Length - 1);
        Vector3 baseline = Vector3.Lerp(start_anchor_position, end_anchor_position, t);
        return baseline + length_offsets[index] * offsetScale;
    }

    // Bod na splajnu Catmull–Rom mezi start_point a end_point (curve_factor 0–1).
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