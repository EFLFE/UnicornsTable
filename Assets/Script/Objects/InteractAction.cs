using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class InteractAction : UdonSharpBehaviour
{
    [SerializeField] UdonSharpBehaviour targetObject;
    [SerializeField] string eventName;

    public override void Interact()
    {
        targetObject.SendCustomEvent(eventName);
    }
}
