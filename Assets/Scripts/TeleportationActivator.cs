// Teleportace: teleportační paprsek je zapnutý, jen dokud uživatel drží přiřazený ovládací prvek.

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class TeleportationActivator : MonoBehaviour
{
    // Paprsek používaný k teleportaci.
    public XRRayInteractor teleport_interacor;

    // Akce, která paprsek zapíná (páčka dopředu).
    public InputActionProperty teleport_activator_action;

    // Paprsek na začátku vypne a začne sledovat aktivaci.
    void Start()
    {
        teleport_interacor.gameObject.SetActive(false);
        teleport_activator_action.action.performed += ActionPerformed;
    }

    // Akce žije i po zániku objektu, proto se odběr musí zrušit.
    void OnDestroy()
    {
        teleport_activator_action.action.performed -= ActionPerformed;
    }

    // Aktivace: zobrazí paprsek.
    private void ActionPerformed(InputAction.CallbackContext context)
    {
        teleport_interacor.gameObject.SetActive(true);
    }

    // Po puštění paprsek vypne.
    void Update()
    {
      if (teleport_activator_action.action.WasReleasedThisFrame())
        {
            teleport_interacor.gameObject.SetActive(false);
        }
    }
}
