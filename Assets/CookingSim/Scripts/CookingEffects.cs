using UnityEngine;

public class CookingEffects : MonoBehaviour
{
    //particle effects
    [SerializeField]
    private ParticleSystem cookingSteam;

    //audio
    [SerializeField]
    private AudioSource sizzlingAudio;

    private bool effectsPlaying = false;

    private void Awake()
    {
        StopEffects();
    }

    public void SetCookingEffects(bool shouldPlay)
    {
        if (effectsPlaying == shouldPlay)
            return;

        effectsPlaying = shouldPlay;

        if (shouldPlay)
        {
            StartEffects();
        }
        else
        {
            StopEffects();
        }
    }

    private void StartEffects()
    {
        if (cookingSteam != null &&
            !cookingSteam.isPlaying)
        {
            cookingSteam.Play();
        }

        if (sizzlingAudio != null &&
            !sizzlingAudio.isPlaying)
        {
            sizzlingAudio.Play();
        }
    }

    private void StopEffects()
    {
        if (cookingSteam != null)
        {
            cookingSteam.Stop(
                true,
                ParticleSystemStopBehavior
                    .StopEmitting
            );
        }

        if (sizzlingAudio != null)
        {
            sizzlingAudio.Stop();
        }

        effectsPlaying = false;
    }

    private void OnDisable()
    {
        StopEffects();
    }
}