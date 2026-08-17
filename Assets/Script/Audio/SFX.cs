using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class SFX : UdonSharpBehaviour
{
    [SerializeField] Nature nature;
    [Space]
    [SerializeField] AudioSource joinSound;
    [SerializeField] AudioSource leaveSound;
    [SerializeField] AudioSource uiClickSound;
    [SerializeField] AudioSource slideAudio;
    [SerializeField] AudioSource shuffleAudio;
    [SerializeField] AudioSource putAudio;
    [SerializeField] AudioSource toggleSelectedCardAudio;
    [SerializeField] AudioSource blipAudio;
    [SerializeField] AudioSource fullResetAudio;
    [SerializeField] AudioSource metalPipeErrorAudio;
    [SerializeField] AudioSource nextTurnAudio;
    [SerializeField] AudioSource nextTurnYouAudio;

    bool isEnabled = true;

    public bool IsEnabled
    {
        get => isEnabled;
        set
        {
            isEnabled = value;
            nature.IsActive = value;
        }
    }

    public void PlayUiClick(Vector3 pos)
    {
        if (isEnabled)
        {
            uiClickSound.gameObject.transform.position = pos;
            uiClickSound.Play();
        }
    }

    public void PlayPlayerJoined()
    {
        if (isEnabled)
            joinSound.Play();
    }

    public void PlayPlayerLeave()
    {
        if (isEnabled)
            leaveSound.Play();
    }

    public void PlaySlideCard(Vector3 pos)
    {
        if (isEnabled)
        {
            slideAudio.gameObject.transform.position = pos;
            slideAudio.Play();
        }
    }

    public void PlayShuffle(Vector3 pos)
    {
        if (isEnabled)
        {
            shuffleAudio.gameObject.transform.position = pos;
            shuffleAudio.Play();
        }
    }

    public void PlayPutCard(Vector3 pos)
    {
        if (isEnabled)
        {
            putAudio.gameObject.transform.position = pos;
            putAudio.Play();
        }
    }

    public void PlayToggleSelectedCard(Vector3 pos)
    {
        if (isEnabled)
        {
            toggleSelectedCardAudio.gameObject.transform.position = pos;
            toggleSelectedCardAudio.Play();
        }
    }

    public void PlayBlip(Vector3 pos)
    {
        if (isEnabled)
        {
            blipAudio.gameObject.transform.position = pos;
            blipAudio.Play();
        }
    }

    public void PlayFullReset()
    {
        if (isEnabled)
            fullResetAudio.Play();
    }

    public void PlayMetalPipeError()
    {
        if (isEnabled)
            metalPipeErrorAudio.Play();
    }

    public void PlayNextTurn(bool youTurn)
    {
        if (isEnabled)
            (youTurn ? nextTurnYouAudio : nextTurnAudio).Play();
    }

}
