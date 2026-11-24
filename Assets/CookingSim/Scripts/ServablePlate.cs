using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ServablePlate : MonoBehaviour
{
    //plate references
    [SerializeField] private BurgerAssemblyStation assemblyStation;
    [SerializeField] private XRGrabInteractable plateGrab;

    //plate status
    public bool IsReadyToServe =>
        assemblyStation != null &&
        assemblyStation.IsOrderComplete;

    public bool IsBeingHeld =>
        plateGrab != null &&
        plateGrab.isSelected;

    private void Awake()
    {
        if (assemblyStation == null)
        {
            assemblyStation = GetComponentInParent<BurgerAssemblyStation>();
        }

        if (plateGrab == null)
        {
            plateGrab = GetComponent<XRGrabInteractable>();
        }
    }
}
