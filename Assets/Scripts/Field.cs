// Fyzika elektrického pole bodových nábojů: intenzita pole a sledování jedné siločáry.
// Vykreslování zajišťuje Field_Lines.

using JetBrains.Annotations;
using Unity.Burst.CompilerServices;
using UnityEngine;

public class Field : MonoBehaviour
{
    // Povoluje uzavírání čar; uplatní se spolu s volbou loop ve Field_Lines.
    public bool loop;

    // Pole jednoho náboje q v bodě p: E = q · r / |r|³.
    // Konstanta 1/(4πε₀) je vynechaná, protože na tvar siločar nemá vliv.
    public static Vector3 OfOne(Vector3 p, Vector3 charge_pos, float q) 
    {
        Vector3 r = p - charge_pos;
        float d = r.magnitude;

        // V místě náboje není pole definované.
        if (d < 1e-4f) return Vector3.zero;
        return q*r/(d*d*d);

    }   

    // Výsledné pole v bodě p jako vektorový součet polí všech nábojů (princip superpozice).
    public static Vector3 At(Vector3 p, Transform[] pos, float[] q)
    {
        Vector3 E = Vector3.zero;
        for (int i = 0; i < pos.Length; i++)
        {
            if (pos[i] == null) continue;
            E += OfOne(p, pos[i].position, q[i]);
        }
        return E;
    }

    // Zda je bod blíž než stop_distance k některému zápornému náboji.
    public static bool NearNegative(Vector3 p, Transform[] pos, float[] q, float stop_distance)
    {
        for (int i = 0; i < pos.Length; i++)
        {
            if(pos[i] != null && q[i] < 0f && Vector3.Distance(p, pos[i].position) < stop_distance) return true;
        }
        return false;
        
    }

    // Sleduje siločáru z bodu start po krocích ve směru pole a uloží body do buffer.
    // Končí u záporného náboje, ve slabém poli (stoppedByWeakField) nebo po zaplnění bufferu.
    // Vrací počet bodů.
    public static int Trace(Vector3 start, Transform[] pos, float[] q, Vector3[] buffer, float step, float stopDist, out bool stoppedByWeakField)
    {
        // Meze proti zacyklení: nejvýš 1000 bodů a nenulový krok.
        int cap = Mathf.Min(buffer.Length, 1000);
        step = Mathf.Max(step, 0.005f);  

        // Zastavovací vzdálenost nesmí být menší než krok, jinak by čára mohla náboj přeskočit.
        float stop = Mathf.Max(stopDist, step);
        stoppedByWeakField = false;

        Vector3 p = start;
        int n = 0;
        while (n < cap)
        {
            buffer[n++] = p;
            if (NearNegative(p, pos, q, stop)) break;

            Vector3 E = At(p, pos, q);
            if (E.sqrMagnitude < 1e-12f ||
                float.IsNaN(E.x) || float.IsInfinity(E.x))
            {
                stoppedByWeakField = true;
                break;
            }

            p += E.normalized * step;
        }
        return n;
    }
}
