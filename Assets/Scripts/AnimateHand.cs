using UnityEngine;
using UnityEngine.InputSystem;

// Synchronizuje pozici prstů animovaného modelu ruky s hodnotami triggeru a gripu ovladače.
public class AnimateHand : MonoBehaviour
{
    // Vstupy XR ovladače: trigger ovládá ohýbání ukazováku, grip ostatní prsty.
    public InputActionProperty trigger_value;
    public InputActionProperty grip_value;

    public Animator hand_animator;

    void Update()
    {
        float trigger = trigger_value.action.ReadValue<float>();
        float grip = grip_value.action.ReadValue<float>();

        hand_animator.SetFloat("Trigger", trigger);
        hand_animator.SetFloat("Grip", grip);

    }
}
