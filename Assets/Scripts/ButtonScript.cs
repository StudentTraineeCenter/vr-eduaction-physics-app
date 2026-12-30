// Fyzické 3D tlačítko pro VR: při dotyku prstem (poke) se zamáčkne v povolené ose
// a po puštění se plynule vrátí zpět. Samotnou akci tlačítka obstarávají události XR Interactable.

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ButtonScript : MonoBehaviour
{
    // Pohyblivá část tlačítka, která se zamačkává.
    public Transform visual_target;

    // Osa pohybu v místních souřadnicích pohyblivé části.
    public Vector3 local_axis;

    // Rychlost návratu do klidové polohy.
    public float reset_speed = 5;

    // Největší úhel (ve stupních) mezi směrem dotyku a osou, při kterém tlačítko reaguje.
    // Brání zamáčknutí z boku nebo zezadu.
    public float follow_angle = 45;

    // Po stisknutí tlačítko zůstane stát, dokud ho prst neopustí.
    private bool freeze = false;

    // Rozdíl mezi polohou tlačítka a prstu v okamžiku prvního dotyku.
    private Vector3 offset;
    private Transform poke_attach_transform;
    private XRBaseInteractable interactable;
    private bool is_following = false;

    // Klidová poloha pohyblivé části.
    private Vector3 initial_local_pos;

    // Zapamatuje klidovou polohu a přihlásí se k událostem dotyku a výběru.
    void Start()
    {
        initial_local_pos = visual_target.localPosition;

        interactable = GetComponent<XRBaseInteractable>();
        interactable.hoverEntered.AddListener(Follow);
        interactable.hoverExited.AddListener(OnHoverExited);
        interactable.selectEntered.AddListener(Freeze);
        interactable.selectExited.AddListener(OnSelectExited);
    }

    // Začátek dotyku: pokud prst přichází ze správného směru, tlačítko ho začne sledovat.
    public void Follow(BaseInteractionEventArgs hover)
    {
        if (hover.interactorObject is XRPokeInteractor interactor)
        {
            is_following = false;
            poke_attach_transform = interactor.attachTransform;
            offset = visual_target.position - poke_attach_transform.position;

            float poke_angle = Vector3.Angle(offset, visual_target.TransformDirection(local_axis));
            if (poke_angle < follow_angle)
            {
                is_following = true;
                freeze = false;
            }
        }
    }

    // Prst tlačítko opustil: přestane ho sledovat a vrací se.
    public void OnHoverExited(BaseInteractionEventArgs hover)
    {
        if (hover.interactorObject is XRPokeInteractor)
        {
            is_following = false;
            freeze = false;
        }
    }

    // Konec stisku: stejné uvolnění jako po opuštění prstem.
    public void OnSelectExited(BaseInteractionEventArgs hover)
    {
        if (hover.interactorObject is XRPokeInteractor)
        {
            is_following = false;
            freeze = false;
        }
    }

    // Stisk zaregistrován: zmrazí tlačítko v zamáčknuté poloze.
    public void Freeze(BaseInteractionEventArgs hover)
    {
        if (hover.interactorObject is XRPokeInteractor)
        {
            freeze = true;
        }
    }

    // Posouvá tlačítko za prstem, nebo ho vrací do klidové polohy.
    void Update()
    {
        if (freeze)
            return;

        if (is_following)
        {
            Vector3 local_target_position = visual_target.InverseTransformPoint(
                poke_attach_transform.position + offset);

            // Z pohybu prstu se použije jen složka ve směru povolené osy.
            Vector3 constrained_local_target_position = Vector3.Project(local_target_position, local_axis);
            visual_target.position = visual_target.TransformPoint(constrained_local_target_position);
        }
        else
        {
            visual_target.localPosition = Vector3.Lerp(
                visual_target.localPosition,
                initial_local_pos,
                Time.deltaTime * reset_speed);
        }
    }
}
