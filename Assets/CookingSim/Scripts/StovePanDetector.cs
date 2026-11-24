using System.Collections.Generic;
using UnityEngine;

public class StovePanDetector : MonoBehaviour
{
    //Stove reference
    public StoveController stove;

    private readonly HashSet<Collider> panColliders = new HashSet<Collider>();

    private FryingPan detectedPan;

    private void OnTriggerEnter(Collider other)
    {
        FryingPan pan = other.GetComponentInParent<FryingPan>();

        if (pan == null)
        {
            return;
        }

        detectedPan = pan;
        panColliders.Add(other);

        stove.SetPan(pan);

        Debug.Log("Frying pan detected");
    }

    private void OnTriggerExit(Collider other)
    {
        if (!panColliders.Remove(other))
        {
            return;
        }

        if (panColliders.Count == 0)
        {
            stove.RemovePan(detectedPan);
            detectedPan = null;

            Debug.Log("Frying pan removed");
        }
    }
}
