using UnityEngine;

// Vytváří kladné nebo záporné náboje na předem určeném místě a předává je systému siločar.
public class Charge_Spawner : MonoBehaviour
{
    public Field_Lines field_lines;
    public GameObject positive_prefab;   // červená kulička
    public GameObject negative_prefab;   // modrá kulička
    public Transform spawn_point;
    public float spread = 0.15f;
    public float charge_magnitude = 1f;
    public int max_charges = 8;

    public void AddPositive() => Spawn(positive_prefab, +charge_magnitude);
    public void AddNegative() => Spawn(negative_prefab, -charge_magnitude);

    void Spawn(GameObject prefab, float value)
    {
        // Zabrání překročení počtu nábojů a náhodnou odchylkou oddělí nové náboje od sebe.
        if (field_lines.charge_point != null && field_lines.charge_point.Length >= max_charges)
        {
            Debug.Log("Maximální počet nábojů.");
            return;
        }

        // Posun, aby nový náboj nevznikl přesně na jiném (singularita pole)
        Vector3 pos = spawn_point.position + Random.insideUnitSphere * spread;
        GameObject charge = Instantiate(prefab, pos, Quaternion.identity);
        field_lines.AddCharge(charge.transform, value);
    }
}