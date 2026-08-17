using UdonSharp;
using UnityEngine;
using UnityEngine.UI;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ConfigUI : UdonSharpBehaviour
{
    [SerializeField] Light sun;
    [SerializeField] GameObject sfx;
    [SerializeField] Slider sunIntensitySlider;

    public void Start()
    {
        sunIntensitySlider.SetValueWithoutNotify(sun.intensity);
    }

    // binds
    public void SunSoftClick() => sun.shadows = LightShadows.Soft;
    public void SunHardClick() => sun.shadows = LightShadows.Hard;
    public void SunOffClick() => sun.shadows = LightShadows.None;
    public void SoundsOff() => sfx.SetActive(false);
    public void SoundsOn() => sfx.SetActive(true);
    public void ApplySunIntensity() => sun.intensity = sunIntensitySlider.value;

}
