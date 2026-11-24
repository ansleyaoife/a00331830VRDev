using UnityEngine;
using UnityEngine.UI;

public class CookingProgressUI : MonoBehaviour
{
    //references
    [SerializeField]
    private StoveController stove;

    [SerializeField]
    private Slider progressSlider;

    [SerializeField]
    private GameObject progressCanvas;

    [SerializeField]
    private Image fillImage;

    //colours
    [SerializeField]
    private Color cookingColor = Color.yellow;

    [SerializeField]
    private Color cookedColor = Color.green;

    [SerializeField]
    private Color burntColor = Color.red;

    private void Update()
    {
        if (stove == null || progressSlider == null)
            return;

        FryingPan pan = stove.CurrentPan;

        CookableIngredient ingredient =
            pan != null ? pan.CurrentIngredient : null;

        bool hasIngredient = ingredient != null;

        if (progressCanvas != null)
        {
            progressCanvas.SetActive(
                hasIngredient && stove.IsOn
            );
        }

        if (!hasIngredient)
            return;

        progressSlider.value =
            ingredient.CookingProgress;

        if (fillImage != null)
        {
            switch (ingredient.CurrentState)
            {
                case CookableIngredient.CookingState.Raw:
                case CookableIngredient.CookingState.Cooking:
                    fillImage.color = cookingColor;
                    break;

                case CookableIngredient.CookingState.Cooked:
                    fillImage.color = cookedColor;
                    break;

                case CookableIngredient.CookingState.Burnt:
                    fillImage.color = burntColor;
                    break;
            }
        }
    }
}