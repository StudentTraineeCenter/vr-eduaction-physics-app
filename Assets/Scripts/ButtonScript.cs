using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Simuluje pohyblivé tlačítko, které sleduje VR interaktor a po uvolnění se vrací do původní pozice.
public class ButtonScript : MonoBehaviour
{
    // Vizualizovaná část tlačítka se posunuje pouze ve směru této místní osy.
    public Transform visual_target;
    public Vector3 local_axis;
    public float reset_speed = 5;
    public float follow_angle = 45;

    private bool freeze = false;
    private Vector3 offset;
    private Transform poke_attach_transform;
    private XRBaseInteractable interactable;
    private bool is_following = false;
    private Vector3 initial_local_pos;

    void Start()
    {
        initial_local_pos = visual_target.localPosition;

        interactable = GetComponent<XRBaseInteractable>();
        interactable.hoverEntered.AddListener(Follow);
        interactable.hoverExited.AddListener(OnHoverExited);
        interactable.selectEntered.AddListener(Freeze);
        interactable.selectExited.AddListener(OnSelectExited);
    }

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

    public void OnHoverExited(BaseInteractionEventArgs hover)
    {
        if (hover.interactorObject is XRPokeInteractor)
        {
            is_following = false;
            freeze = false;
        }
    }

    public void OnSelectExited(BaseInteractionEventArgs hover)
    {
        if (hover.interactorObject is XRPokeInteractor)
        {
            is_following = false;
            freeze = false;
        }
    }

    public void Freeze(BaseInteractionEventArgs hover)
    {
        if (hover.interactorObject is XRPokeInteractor)
        {
            freeze = true;
        }
    }

    void Update()
    {
        if (freeze)
            return;

        if (is_following)
        {
            Vector3 local_target_position = visual_target.InverseTransformPoint(
                poke_attach_transform.position + offset);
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
