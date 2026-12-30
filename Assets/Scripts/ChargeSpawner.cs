// Přidávání nábojů tlačítky: vytvoří kladnou nebo zápornou kuličku
// a zaregistruje ji do systému siločar.

using UnityEngine;

public class Charge_Spawner : MonoBehaviour
{
    public Field_Lines field_lines;

    // Prefab kladného (červeného) náboje.
    public GameObject positive_prefab;

    // Prefab záporného (modrého) náboje.
    public GameObject negative_prefab;

    // Místo, kde se nový náboj objeví.
    public Transform spawn_point;

    // Náhodný rozptyl kolem spawn_point (m).
    public float spread = 0.15f;

    // Velikost nového náboje.
    public float charge_magnitude = 1f;

    // Nejvyšší počet nábojů v místnosti.
    public int max_charges = 8;

    // Skryté kopie předloh. Předlohou bývá kulička přímo ze scény, kterou může uživatel
    // odstranit nebo zrovna držet; kopie zůstane použitelná.
    Transform template_holder;
    GameObject positive_template;
    GameObject negative_template;

    // Vytvoří kopie pod neaktivním objektem, takže se samy nespustí.
    void Awake()
    {
        GameObject holder = new GameObject("Charge Templates");
        holder.SetActive(false);
        template_holder = holder.transform;
        positive_template = CreateTemplate(positive_prefab);
        negative_template = CreateTemplate(negative_prefab);
    }

    GameObject CreateTemplate(GameObject prefab) =>
        prefab == null ? null : Instantiate(prefab, template_holder, false);

    void OnDestroy()
    {
        if (template_holder != null)
            Destroy(template_holder.gameObject);
    }

    // Volají je tlačítka ve scéně.
    public void AddPositive() => Spawn(positive_template, +charge_magnitude);
    public void AddNegative() => Spawn(negative_template, -charge_magnitude);

    // Vytvoří náboj, pokud není dosažen limit.
    void Spawn(GameObject template, float value)
    {
        if (field_lines.charge_point != null && field_lines.charge_point.Length >= max_charges)
        {
            Debug.Log("Maximální počet nábojů.");
            return;
        }

        // Náhodný posun, aby nový náboj nevznikl přesně na jiném (tam by pole nebylo definované).
        Vector3 pos = spawn_point.position + Random.insideUnitSphere * spread;
        GameObject charge = Instantiate(template, pos, Quaternion.identity);
        field_lines.AddCharge(charge.transform, value);
    }
}