using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.Udon.Common.Enums;

// play music from player.
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class Speaker : UdonSharpBehaviour
{
    [SerializeField] AudioSource song;
    [SerializeField] Slider volumeSlider;

    private void Start()
    {
        SendCustomEventDelayedSeconds(nameof(StartDelayed), 3f, EventTiming.FixedUpdate);
    }

    public void StartDelayed()
    {
        song.Play();
    }

    public void WhenVolumeChanged()
    {
        song.volume = volumeSlider.value / 2f;
    }

}
