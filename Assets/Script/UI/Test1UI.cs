using TMPro;
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class Test1UI : UdonSharpBehaviour
{
    [SerializeField] GameController game;
    [Space]
    [SerializeField] TextMeshProUGUI xText;
    [SerializeField] TextMeshProUGUI yText;
    [SerializeField] TextMeshProUGUI zText;
    [SerializeField] Slider xSlider;
    [SerializeField] Slider ySlider;
    [SerializeField] Slider zSlider;
    [Space]
    [SerializeField] TextMeshProUGUI xRotText;
    [SerializeField] TextMeshProUGUI yRotText;
    [SerializeField] TextMeshProUGUI zRotText;
    [SerializeField] Slider xRotSlider;
    [SerializeField] Slider yRotSlider;
    [SerializeField] Slider zRotSlider;

    public float SliderPosX => xSlider.value;
    public float SliderPosY => ySlider.value;
    public float SliderPosZ => zSlider.value;
    
    public float SliderRotX => xRotSlider.value;
    public float SliderRotY => yRotSlider.value;
    public float SliderRotZ => zRotSlider.value;

    private void Start()
    {
        Apply();
    }

    public void Apply()
    {
        xText.text = System.Math.Round(xSlider.value,3).ToString();
        yText.text = System.Math.Round(ySlider.value,3).ToString();
        zText.text = System.Math.Round(zSlider.value,3).ToString();
        
        xRotText.text = System.Math.Round(xRotSlider.value,3).ToString();
        yRotText.text = System.Math.Round(yRotSlider.value,3).ToString();
        zRotText.text = System.Math.Round(zRotSlider.value,3).ToString();
    }

}
