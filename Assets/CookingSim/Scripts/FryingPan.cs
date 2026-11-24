using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class FryingPan : MonoBehaviour
{
    //ingredient socket
    [SerializeField]
    private XRSocketInteractor ingredientSocket;
    private CookableIngredient currentIngredient;
    public CookableIngredient CurrentIngredient => currentIngredient;

    private void OnEnable()
    {
        if (ingredientSocket == null) return;

        ingredientSocket.selectEntered.AddListener(OnIngredientAdded);

        ingredientSocket.selectExited.AddListener(OnIngredientRemoved);
    }

    private void OnDisable()
    {
        if (ingredientSocket == null) return;

        ingredientSocket.selectEntered.RemoveListener(OnIngredientAdded);

        ingredientSocket.selectExited.RemoveListener(OnIngredientRemoved);
    }

    private void OnIngredientAdded(SelectEnterEventArgs args)
    {
        GameObject ingredientObject = args.interactableObject.transform.gameObject;

        currentIngredient = ingredientObject.GetComponentInParent<CookableIngredient>();

        if (currentIngredient != null)
        {
            Debug.Log("Ingredient added to frying pan");
        }
    }

    private void OnIngredientRemoved(SelectExitEventArgs args)
    {
        currentIngredient = null;

        Debug.Log("Ingredient removed from frying pan");
    }

    public void CookIngredient(float deltaTime)
    {
        if (currentIngredient == null) return;

        currentIngredient.Cook(deltaTime);
    }
}
