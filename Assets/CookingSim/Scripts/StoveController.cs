
using UnityEngine;

public class StoveController : MonoBehaviour
{
    //stove settings
    [SerializeField]
    private bool isOn = false;

    //pan detection
    [SerializeField]
    private FryingPan currentPan;

    private bool wasCooking = false;

    //extractor fan audio
    [SerializeField]
    private AudioSource extractorFanSound;

    private CookingEffects currentEffects;

    public bool IsOn => isOn;

    public FryingPan CurrentPan => currentPan;

    public bool IsCooking =>
        isOn && currentPan != null;

    private void Start()
    {
        //sync fan audio with the stove state
        UpdateExtractorFanAudio();
    }

    private void Update()
    {
        if (IsCooking)
        {
            currentPan.CookIngredient(
                Time.deltaTime
            );
        }

        UpdateCookingEffects();

        if (IsCooking != wasCooking)
        {
            Debug.Log(IsCooking
                ? "Stove heating pan!"
                : "Stove stopped heating pan");

            wasCooking = IsCooking;
        }
    }

    public void ToggleStove()
    {
        isOn = !isOn;

        Debug.Log(isOn
            ? "Stove turned ON"
            : "Stove turned OFF");

        //trigger effects
        UpdateCookingEffects();

        //trigger extractor fan audio
        UpdateExtractorFanAudio();
    }

    public void SetPan(FryingPan pan)
    {
        if (pan == null)
            return;

        if (currentPan != null &&
            currentPan != pan)
        {
            StopCurrentEffects();
        }

        currentPan = pan;

        currentEffects =
            pan.GetComponent<CookingEffects>();

        Debug.Log("Frying pan placed on stove");

        UpdateCookingEffects();
    }

    public void RemovePan(FryingPan pan)
    {
        if (currentPan != pan)
            return;

        StopCurrentEffects();

        currentPan = null;
        currentEffects = null;

        Debug.Log("Frying pan removed from stove");
    }

    private void UpdateCookingEffects()
    {
        if (currentEffects == null)
            return;

        bool shouldPlay = false;

        if (IsCooking)
        {
            CookableIngredient ingredient =
                currentPan.CurrentIngredient;

            shouldPlay =
                ingredient != null &&
                !ingredient.IsBurnt;
        }

        currentEffects.SetCookingEffects(
            shouldPlay
        );
    }

    private void StopCurrentEffects()
    {
        if (currentEffects != null)
        {
            currentEffects.SetCookingEffects(false);
        }
    }

    private void UpdateExtractorFanAudio()
    {
        if (extractorFanSound == null)
            return;

        if (isOn)
        {
            //start fan sound when stove is on
            if (!extractorFanSound.isPlaying)
                extractorFanSound.Play();
        }
        else
        {
            //stop fan sound when stove is off
            if (extractorFanSound.isPlaying)
                extractorFanSound.Stop();
        }
    }

    private void OnDisable()
    {
        StopCurrentEffects();

        //stop fan audio when stove is disabled
        if (extractorFanSound != null)
            extractorFanSound.Stop();
    }
}
