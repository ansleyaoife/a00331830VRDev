using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Knife : MonoBehaviour
{
    [SerializeField]
    private XRGrabInteractable grabInteractable;

    public bool IsHeld =>
        grabInteractable != null &&
        grabInteractable.isSelected;

    private void Awake()
    {
        if (grabInteractable == null)
        {
            grabInteractable =
                GetComponent<XRGrabInteractable>();
        }
    }
}