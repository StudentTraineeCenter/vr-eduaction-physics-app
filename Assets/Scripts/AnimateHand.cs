// Based on Valem's tutorial "How to Make a VR Game in Unity 6.2 - Part 2": https://www.youtube.com/watch?v=9l2pEJJ3_qE
// Animace ruky: podle stisku triggeru a gripu na ovladači ohýbá prsty modelu ruky.
// Skript patří na model ruky; vstupy a Animator se přiřazují v Inspectoru.

using UnityEngine;
using UnityEngine.InputSystem;

public class AnimateHand : MonoBehaviour
{
    // Vstupní akce ovladače (hodnoty 0–1). Trigger ohýbá ukazovák, grip ostatní prsty.
    public InputActionProperty trigger_value;
    public InputActionProperty grip_value;

    // Animator ruky s parametry "Trigger" a "Grip".
    public Animator hand_animator;

    // Každý snímek přepíše hodnoty z ovladače do parametrů animace.
    void Update()
    {
        float trigger = trigger_value.action.ReadValue<float>();
        float grip = grip_value.action.ReadValue<float>();

        hand_animator.SetFloat("Trigger", trigger);
        hand_animator.SetFloat("Grip", grip);

    }
}
