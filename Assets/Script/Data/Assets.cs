using TMPro;
using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class Assets : UdonSharpBehaviour
{
    public TextMeshPro TitleCardText;
    public TextMeshPro DescCardText;
    public TextMeshPro ExtraCardText;
    public GameObject CardPlusObject;
    public GameObject CardPrefab;
    public GameObject CardDataObjectPrefab;
    public GameObject ArrowPrefab;
    public GameObject ActivePlayerPS;
}
