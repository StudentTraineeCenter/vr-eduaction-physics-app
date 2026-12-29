using UnityEngine;
using UnityEngine.Events;

// Převádí úhel HingeJoint na dvoustavovou událost: páka zapnuta nebo vypnuta.
public class Lever : MonoBehaviour
{
    public float on_above = 0.8f;   // podíl výchylky (0–1), nad kterým se zapne
    public float off_under = 0.2f;   // pod kterým se vypne (hystereze proti blikání)
    public UnityEvent<bool> change;

    public HingeJoint hj;
    bool on;

    void Update()
    {
        if (hj == null)
            return;

        // Normalizovaný úhel páky převádíme na interval 0–1.
        float min = hj.limits.min, max = hj.limits.max;
        float t = Mathf.InverseLerp(min, max, hj.angle);   // 0–1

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