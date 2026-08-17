using UdonSharp;
using UnityEngine;

// Возможность положить карту на стол
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class SlotObject : MyInteractObject
{
    /// <summary> Slot ID (0 - none). </summary>
    public byte SlotID { get; set; }
    public Vector3 SlotPos { get; set; }
}
