// Výběr náboje ovladačem: když na náboj uživatel míří a stiskne trigger, otevře panel úprav.
// Komponentu na náboje přidává automaticky Field_Lines.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ChargeSelection : MonoBehaviour
{
    // Rozsah velikosti náboje, kterou lze nastavit.
    public const float MinMagnitude = 0.1f;
    public const float MaxMagnitude = 3f;

    // Jeden panel společný pro všechny náboje; vytvoří se při prvním použití.
    static ChargeSelectionPanel panel;

    Field_Lines fieldLines;
    XRBaseInteractable interactable;

    // Ovladače, které na náboj právě míří.
    readonly List<XRBaseInputInteractor> hoveringInteractors = new List<XRBaseInputInteractor>();

    // Náhradní hodnota, kdyby náboj v seznamu Field_Lines nebyl.
    float originalMagnitude = 1f;
    bool initialized;

    // Propojí náboj se systémem siločar a zajistí, aby na něj šlo mířit.
    public void Initialize(Field_Lines owner)
    {
        fieldLines = owner;
        interactable = GetComponent<XRBaseInteractable>();
        if (interactable == null)
            interactable = GetComponentInParent<XRBaseInteractable>();
        if (interactable == null)
            interactable = gameObject.AddComponent<XRSimpleInteractable>();

        if (!initialized)
        {
            if (fieldLines.TryGetChargeValue(transform, out float value))
                originalMagnitude = Mathf.Max(MinMagnitude, Mathf.Abs(value));
            initialized = true;
        }

        interactable.hoverEntered.RemoveListener(OnHoverEntered);
        interactable.hoverEntered.AddListener(OnHoverEntered);
        interactable.hoverExited.RemoveListener(OnHoverExited);
        interactable.hoverExited.AddListener(OnHoverExited);
    }

    void OnDisable()
    {
        if (interactable != null)
        {
            interactable.hoverEntered.RemoveListener(OnHoverEntered);
            interactable.hoverExited.RemoveListener(OnHoverExited);
        }
        hoveringInteractors.Clear();
    }

    void OnHoverEntered(HoverEnterEventArgs args)
    {
        if (args.interactorObject is XRBaseInputInteractor interactor &&
            !hoveringInteractors.Contains(interactor))
            hoveringInteractors.Add(interactor);
    }

    void OnHoverExited(HoverExitEventArgs args)
    {
        if (args.interactorObject is XRBaseInputInteractor interactor)
            hoveringInteractors.Remove(interactor);
    }

    // Sleduje stisk triggeru na ovladačích, které na náboj míří.
    void Update()
    {
        for (int i = hoveringInteractors.Count - 1; i >= 0; i--)
        {
            XRBaseInputInteractor interactor = hoveringInteractors[i];
            if (interactor == null)
            {
                hoveringInteractors.RemoveAt(i);
                continue;
            }

            if (interactor.activateInput.ReadWasPerformedThisFrame())
            {
                ShowPanel();
                return;
            }
        }
    }

    // Otevře panel pro tento náboj.
    void ShowPanel()
    {
        if (panel == null)
        {
            GameObject panelObject = new GameObject("Charge Selection UI", typeof(RectTransform));
            panel = panelObject.AddComponent<ChargeSelectionPanel>();
        }

        panel.Show(this);
    }

    // Velikost náboje bez znaménka.
    public float Magnitude
    {
        get
        {
            return fieldLines.TryGetChargeValue(transform, out float value)
                ? Mathf.Abs(value)
                : originalMagnitude;
        }
    }

    // Hodnota náboje se znaménkem.
    public float ChargeValue
    {
        get
        {
            return fieldLines.TryGetChargeValue(transform, out float value)
                ? value
                : originalMagnitude;
        }
    }

    // Změní velikost náboje, znaménko zůstává.
    public void SetMagnitude(float magnitude)
    {
        magnitude = Mathf.Clamp(magnitude, MinMagnitude, MaxMagnitude);
        fieldLines.SetChargeMagnitude(transform, magnitude);
    }

    // Po dokončení úprav vytvoří siločáry znovu (jejich počet závisí na velikosti náboje).
    public void FinishEditing()
    {
        fieldLines.RefreshLines();
    }

    // Odebere náboj ze simulace i ze scény.
    public void Delete()
    {
        if (!fieldLines.RemoveCharge(transform))
        {
            Debug.LogWarning("Charge could not be removed from its field.", this);
            return;
        }

        Destroy(gameObject);
    }
}
