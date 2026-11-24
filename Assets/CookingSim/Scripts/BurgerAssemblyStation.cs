
using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit;

public class BurgerAssemblyStation : MonoBehaviour
{
    //burger sockets
    [SerializeField] private XRSocketInteractor bottomBunSocket;

    [SerializeField] private XRSocketInteractor pattySocket;

    [SerializeField] private XRSocketInteractor cheeseSocket;

    [SerializeField] private XRSocketInteractor lettuceSocket;

    [SerializeField] private XRSocketInteractor topBunSocket;

    //orderUI checkmarks
    [SerializeField] private GameObject topBunCheck;
    [SerializeField] private GameObject lettuceCheck;
    [SerializeField] private GameObject cheeseCheck;
    [SerializeField] private GameObject pattyCheck;
    [SerializeField] private GameObject bottomBunCheck;

    //orderUI text
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private TMP_Text statusText;

    //completion effects
    [SerializeField] private ParticleSystem completionConfetti;
    [SerializeField] private AudioSource completionSound;

    private bool burgerCompleted = false;

    public bool IsOrderComplete => IsBurgerComplete();

    private void Start()
    {
        UpdateOrder();
    }

    private void Update()
    {
        UpdateOrder();
    }

    private void UpdateOrder()
    {
        //check ingredients in sockets
        bool hasBottomBun = HasIngredient(bottomBunSocket);
        bool hasPatty = HasCookedPatty();
        bool hasCheese = HasIngredient(cheeseSocket);
        bool hasLettuce = HasIngredient(lettuceSocket);
        bool hasTopBun = HasIngredient(topBunSocket);

        //check ingredients in correct order
        bool step1 = hasBottomBun;
        bool step2 = step1 && hasPatty;
        bool step3 = step2 && hasCheese;
        bool step4 = step3 && hasLettuce;
        bool step5 = step4 && hasTopBun;

        //update UI checkmarks
        SetCheck(bottomBunCheck, step1);
        SetCheck(pattyCheck, step2);
        SetCheck(cheeseCheck, step3);
        SetCheck(lettuceCheck, step4);
        SetCheck(topBunCheck, step5);

        //count completed ingredients
        int completedSteps = 0;

        if (step1) completedSteps++;
        if (step2) completedSteps++;
        if (step3) completedSteps++;
        if (step4) completedSteps++;
        if (step5) completedSteps++;

        //update progress text
        if (progressText != null)
        {
            progressText.text = completedSteps + "/5 Ingredients";
        }

        //check if burger is complete
        if (IsBurgerComplete())
        {
            if (statusText != null)
            {
                statusText.text = "ORDER COMPLETE!";
            }

            if (!burgerCompleted)
            {
                burgerCompleted = true;

                Debug.Log("Burger assembled successfully!");

                //play completion effects
                if (completionConfetti != null)
                {
                    completionConfetti.Play();
                }

                if (completionSound != null)
                {
                    completionSound.Play();
                }
            }
        }
        else
        {
            burgerCompleted = false;

            //update status text
            if (statusText != null)
            {
                switch (completedSteps)
                {
                    case 0:
                        statusText.text = "Add bottom bun";
                        break;

                    case 1:
                        statusText.text = "Add cooked patty";
                        break;

                    case 2:
                        statusText.text = "Add cheese";
                        break;

                    case 3:
                        statusText.text = "Add lettuce";
                        break;

                    case 4:
                        statusText.text = "Add top bun";
                        break;
                }
            }
        }
    }

    private bool HasIngredient(XRSocketInteractor socket)
    {
        if (socket == null)
            return false;

        return socket.hasSelection &&
               socket.firstInteractableSelected != null;
    }

    private bool HasCookedPatty()
    {
        if (!HasIngredient(pattySocket))
            return false;

        CookableIngredient patty =
            pattySocket
                .firstInteractableSelected
                .transform
                .GetComponentInParent<CookableIngredient>();

        if (patty == null)
            return false;

        return patty.CurrentState ==
            CookableIngredient.CookingState.Cooked;
    }

    private void SetCheck(GameObject checkmark, bool checkedState)
    {
        if (checkmark != null)
        {
            checkmark.SetActive(checkedState);
        }
    }

    private bool IsBurgerComplete()
    {
        if (bottomBunSocket == null ||
            pattySocket == null ||
            cheeseSocket == null ||
            lettuceSocket == null ||
            topBunSocket == null)
        {
            return false;
        }

        if (!bottomBunSocket.hasSelection ||
            !pattySocket.hasSelection ||
            !cheeseSocket.hasSelection ||
            !lettuceSocket.hasSelection ||
            !topBunSocket.hasSelection)
        {
            return false;
        }

        CookableIngredient patty =
            pattySocket
                .firstInteractableSelected
                .transform
                .GetComponentInParent<CookableIngredient>();

        if (patty == null)
            return false;

        if (patty.CurrentState !=
            CookableIngredient.CookingState.Cooked)
        {
            return false;
        }

        return true;
    }
}
