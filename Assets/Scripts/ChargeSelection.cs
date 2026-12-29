using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Reaguje na VR kurzor nad nábojem a otevírá panel pro změnu jeho velikosti nebo odstranění.
public class ChargeSelection : MonoBehaviour
{
    const float MinMagnitude = 0.1f;
    const float MaxMagnitude = 3f;

    static ChargeSelectionPanel panel;

    Field_Lines fieldLines;
    XRBaseInteractable interactable;
    readonly List<XRBaseInputInteractor> hoveringInteractors = new List<XRBaseInputInteractor>();
    float originalMagnitude = 1f;
    bool initialized;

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

    void ShowPanel()
    {
        if (panel == null)
        {
            GameObject panelObject = new GameObject("Charge Selection UI", typeof(RectTransform));
            panel = panelObject.AddComponent<ChargeSelectionPanel>();
        }

        panel.Show(this);
    }

    public float Magnitude
    {
        get
        {
            return fieldLines.TryGetChargeValue(transform, out float value)
                ? Mathf.Abs(value)
                : originalMagnitude;
        }
    }

    public float ChargeValue
    {
        get
        {
            return fieldLines.TryGetChargeValue(transform, out float value)
                ? value
                : originalMagnitude;
        }
    }

    public void SetMagnitude(float magnitude)
    {
        magnitude = Mathf.Clamp(magnitude, MinMagnitude, MaxMagnitude);
        fieldLines.SetChargeMagnitude(transform, magnitude);
    }

    public void FinishEditing()
    {
        fieldLines.RefreshLines();
    }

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
