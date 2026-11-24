
using UnityEngine;
using TMPro;

public class ServingStation : MonoBehaviour
{
    //serving UI
    [SerializeField] private TMP_Text servingStatusText;
    [SerializeField] private TMP_Text scoreText;

    //completion effects
    [SerializeField] private ParticleSystem servingConfetti;
    [SerializeField] private AudioSource servingSound;

    //completion screen
    [SerializeField] private CompletionScreen completionScreen;

    //score
    [SerializeField] private int score = 0;

    private bool orderServed = false;

    private void Start()
    {
        if (servingStatusText != null)
        {
            servingStatusText.text = "Place order here";
        }

        UpdateScore();
    }

    private void OnTriggerStay(Collider other)
    {
        if (orderServed)
            return;

        //ignore trigger colliders
        if (other.isTrigger)
            return;

        ServablePlate plate =
            other.GetComponentInParent<ServablePlate>();

        if (plate == null && other.attachedRigidbody != null)
        {
            plate = other.attachedRigidbody
                .GetComponent<ServablePlate>();
        }

        if (plate == null)
            return;

        //wait until the player releases the plate
        if (plate.IsBeingHeld)
            return;

        //check if the burger is complete
        if (plate.IsReadyToServe)
        {
            ServeOrder();
        }
        else
        {
            if (servingStatusText != null)
            {
                servingStatusText.text =
                    "Order incomplete!";
            }
        }
    }

    private void ServeOrder()
    {
        orderServed = true;
        score += 10;

        Debug.Log("Order served successfully!");

        //update serving UI
        if (servingStatusText != null)
        {
            servingStatusText.text =
                "ORDER SERVED!";
        }

        UpdateScore();

        //play completion effects
        if (servingConfetti != null)
        {
            servingConfetti.Play();
        }

        if (servingSound != null)
        {
            servingSound.Play();
        }

        //show game completion screen
        if (completionScreen != null)
        {
            completionScreen.ShowCompletion();
        }
    }

    private void UpdateScore()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}
