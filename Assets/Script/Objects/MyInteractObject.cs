using UdonSharp;
using UnityEngine;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MyInteractObject : UdonSharpBehaviour
{
    [Header("MyInteractObject")]
    [SerializeField] BoxCollider focusCollider;
    [SerializeField] GameObject hoveredStateObject;
    [SerializeField] TMPro.TextMeshPro hoverTmp;

    public bool AllowPickup;
    public bool AllowClick = true;

    public BoxCollider GetBoxCollider => focusCollider;
    public bool IsPickedUp { get; set; }
    public bool IsHovered { get; private set; }

    public string MyInteractionText
    {
        get => hoverTmp == null ? "" : hoverTmp.text;
        set
        {
            if (hoverTmp != null && hoverTmp.text != value)
                hoverTmp.text = value;
        }
    }

    public bool IsPickupable
    {
        get => focusCollider.enabled;
        set
        {
            if (focusCollider.enabled != value)
                focusCollider.enabled = value;
        }
    }

    private void Awake()
    {
        if (hoverTmp != null)
            hoverTmp.gameObject.SetActive(false);
    }

    public void InternalUpdate(GameController game)
    {
        if (hoverTmp != null && !string.IsNullOrEmpty(hoverTmp.text) && IsHovered)
        {
            // rotate text to head
            Vector3 headRot = game.LocalPlayerService.HeadRotate.eulerAngles;
            hoverTmp.gameObject.transform.localRotation = Quaternion.Euler(0, headRot.y, 0);
        }
    }

    public virtual void WhenInteractHover()
    {
        if (!IsPickedUp)
        {
            if (hoverTmp != null)
                Ext.SetActiveFast(hoverTmp.gameObject, true);
            Ext.SetActiveFast(hoveredStateObject, true);
            IsHovered = true;
        }
    }

    public virtual void WhenInteractHoverLost()
    {
        IsHovered = false;
        Ext.SetActiveFast(hoveredStateObject, false);
        if (hoverTmp != null)
            Ext.SetActiveFast(hoverTmp.gameObject, false);
    }

    /// <summary> When LMB or Right/Left trigger. </summary>
    public virtual void WhenInteractClick()
    {
    }
    
    /// <summary> When RMB or Right/Left grip. </summary>
    public virtual void WhenAltInteractClick()
    {
    }

    public virtual void WhenInteractPickedUp()
    {
        IsPickedUp = true;
        Ext.SetActiveFast(hoveredStateObject, false);
    }

    public virtual void WhenInteractDrop()
    {
        IsPickedUp = false;
    }

}
