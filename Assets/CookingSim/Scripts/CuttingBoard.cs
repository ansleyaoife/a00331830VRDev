using UnityEngine;

public class CuttingBoard : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something entered.");
        CuttableIngredient ingredient =
            other.GetComponentInParent<CuttableIngredient>();

        if (ingredient != null)
        {
            ingredient.SetOnCuttingBoard(true);
            Debug.Log("Ingredient in place yes yes");
        }
        else
        {
            Debug.LogError("No ingredient detected ya bleedin donut");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        CuttableIngredient ingredient =
            other.GetComponentInParent<CuttableIngredient>();

        if (ingredient != null)
        {
            ingredient.SetOnCuttingBoard(false);
        }
    }
}