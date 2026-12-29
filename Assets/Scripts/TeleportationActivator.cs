using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Aktivuje teleportovací paprsek pouze po dobu držení přiřazeného ovládacího tlačítka.
public class TeleportationActivator : MonoBehaviour
{
    public XRRayInteractor teleport_interacor;
    public InputActionProperty teleport_activator_action;
    void Start()
    {
        teleport_interacor.gameObject.SetActive(false);
        teleport_activator_action.action.performed += ActionPerformed;

    }

    private void ActionPerformed(InputAction.CallbackContext context)
    {
        teleport_interacor.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
      if (teleport_activator_action.action.WasReleasedThisFrame())
        {
            teleport_interacor.gameObject.SetActive(false);
        }
    }
}
