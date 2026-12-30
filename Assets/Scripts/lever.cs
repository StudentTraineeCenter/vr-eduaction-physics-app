// Páka jako přepínač: z úhlu HingeJointu vytváří událost zapnuto/vypnuto
// (například pro zobrazení siločar).

using UnityEngine;
using UnityEngine.Events;

public class Lever : MonoBehaviour
{
    // Výchylka (0–1), nad kterou se páka zapne.
    public float on_above = 0.8f;

    // Výchylka, pod kterou se vypne. Rozdíl obou mezí brání rychlému přepínání.
    public float off_under = 0.2f;

    // Akce po přepnutí; nastavuje se v Inspectoru.
    public UnityEvent<bool> change;

    // Kloub páky s nastavenými limity.
    public HingeJoint hj;
    bool on;

    // Sleduje úhel a při překročení meze vyvolá událost.
    void Update()
    {
        if (hj == null)
            return;

        float min = hj.limits.min, max = hj.limits.max;

        // Úhel mezi limity kloubu převedený na 0–1.
        float t = Mathf.InverseLerp(min, max, hj.angle);

        if (!on && t > on_above)
        {
            on = true;
            change.Invoke(true);
        }
        else if (on && t < off_under)
        {
            on = false;
            change.Invoke(false);
        }
    }
}