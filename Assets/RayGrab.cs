using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class RayGrab : MonoBehaviour
{
    public Transform grab_point;

    public void Grab(SelectEnterEventArgs args)
    {
        if (grab_point == null)
        {
            Debug.LogError("RayGrab requires a grab_point.", this);
            return;
        }

        Transform grabbedObject = args.interactableObject.transform;
        grabbedObject.SetPositionAndRotation(grab_point.position, grab_point.rotation);
    }
}
