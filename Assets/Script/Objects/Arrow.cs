using UdonSharp;
using UnityEngine;
using VRC.Udon.Common.Interfaces;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class Arrow : MyInteractObject
{
    ArrowService arrowService;
    // binded action
    UdonSharpBehaviour target;
    string nameOfMethod;

    [Header("Arrow")]
    [SerializeField] Transform rotateObj;
    [SerializeField] BoxCollider boxCollider;

    /// <summary> Если задан, при клике будет вызван target.SendCustomNetworkEvent(NetworkEventTarget.Self, nameOfMethod, NetID). </summary>
    public byte NetID;
    public float RotateSpeed;

    public bool IsVisible
    {
        get => gameObject.activeSelf;
        set
        {
            Ext.SetActiveFast(gameObject, value);
        }
    }

    public Vector3 WPos
    {
        get => transform.position;
        set => transform.position = value;
    }

    public float Scale
    {
        get => transform.localScale.x;
        set => transform.localScale = new Vector3(value, value, value);
    }

    public void Init(ArrowService arrowService)
    {
        this.arrowService = arrowService;
    }

    private void Update()
    {
        if (RotateSpeed != 0f)
            rotateObj.Rotate(0, RotateSpeed * Time.deltaTime, 0);
    }

    public void BindCustomEvent(UdonSharpBehaviour target, string nameOfMethod)
    {
        this.target = target;
        this.nameOfMethod = nameOfMethod;
        boxCollider.enabled = true;

        MyInteractionText = nameOfMethod; // TEST
    }

    public void ClearCustomEvent()
    {
        target = null;
        nameOfMethod = null;
        boxCollider.enabled = false;
    }

    public void CallBindedCustomEvent()
    {
        if (target != null)
        {
            if (NetID == 0)
                target.SendCustomEvent(nameOfMethod);
            else
                target.SendCustomNetworkEvent(NetworkEventTarget.Self, nameOfMethod, NetID);
        }
    }

    public override void WhenInteractClick()
    {
        base.WhenInteractClick();
        arrowService.LastClickedArrow = this;
        CallBindedCustomEvent();
    }

}
