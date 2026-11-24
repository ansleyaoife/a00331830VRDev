using UnityEngine;

public class CookableIngredient : MonoBehaviour
{
    public enum CookingState
    {
        Raw,
        Cooking,
        Cooked,
        Burnt
    }

    //cooking settings
    [SerializeField]
    private float cookingTime = 10f;

    [SerializeField]
    private float burningTime = 5f;

    [SerializeField]
    private float currentCookingTime = 0f;

    //current state
    [SerializeField]
    private CookingState currentState =
        CookingState.Raw;

    //visuals
    [SerializeField]
    private Renderer ingredientRenderer;

    [SerializeField]
    private Color cookedColor =
        new Color(0.55f, 0.3f, 0.12f);

    [SerializeField]
    private Color burntColor =
        new Color(0.12f, 0.07f, 0.04f);

    private Color rawColor;
    private Material ingredientMaterial;

    public CookingState CurrentState =>
        currentState;

    public bool IsCooked =>
        currentState == CookingState.Cooked;

    public bool IsBurnt =>
        currentState == CookingState.Burnt;

    public float CookingProgress =>
        Mathf.Clamp01(
            currentCookingTime / cookingTime
        );

    private void Awake()
    {
        cookingTime = Mathf.Max(0.01f, cookingTime);
        burningTime = Mathf.Max(0.01f, burningTime);

        if (ingredientRenderer == null)
        {
            ingredientRenderer =
                GetComponentInChildren<Renderer>();
        }

        if (ingredientRenderer != null)
        {
            ingredientMaterial =
                ingredientRenderer.material;

            rawColor = ingredientMaterial.color;
        }
    }

    public void Cook(float deltaTime)
    {
        if (currentState == CookingState.Burnt)
            return;

        currentCookingTime += deltaTime;

        UpdateState();
        UpdateAppearance();
    }

    private void UpdateState()
    {
        CookingState newState;

        if (currentCookingTime >=
            cookingTime + burningTime)
        {
            newState = CookingState.Burnt;
        }
        else if (currentCookingTime >= cookingTime)
        {
            newState = CookingState.Cooked;
        }
        else if (currentCookingTime > 0f)
        {
            newState = CookingState.Cooking;
        }
        else
        {
            newState = CookingState.Raw;
        }

        if (newState == currentState)
            return;

        currentState = newState;

        Debug.Log(
            gameObject.name +
            " changed state to " +
            currentState
        );
    }

    private void UpdateAppearance()
    {
        if (ingredientMaterial == null)
            return;

        if (currentState == CookingState.Burnt)
        {
            ingredientMaterial.color = burntColor;
        }
        else if (currentState ==
                 CookingState.Cooked)
        {
            ingredientMaterial.color = cookedColor;
        }
        else
        {
            ingredientMaterial.color = Color.Lerp(
                rawColor,
                cookedColor,
                CookingProgress
            );
        }

        //gradually darken after fully cooked
        if (currentState == CookingState.Cooked)
        {
            float burnProgress = Mathf.Clamp01(
                (currentCookingTime - cookingTime)
                / burningTime
            );

            ingredientMaterial.color = Color.Lerp(
                cookedColor,
                burntColor,
                burnProgress
            );
        }
    }
}