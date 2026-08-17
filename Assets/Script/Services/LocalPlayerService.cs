using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon.Common;

public enum UserLangEnum : byte
{
    Rus = 0,
    Eng = 1,

    None = 2,
}

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class LocalPlayerService : UdonSharpBehaviour
{
    // GetAvatarEyeHeightAsMeters даст лишь итоговую позицию над головой, а нужно в камере
    [SerializeField, Range(0.5f, 1.5f)] float eyeHeightModify = 0.918f;

    // Крепится на правую руку (которая на самом деле запястье, а не ладонь).
    // Тольк что бы взяв карту она была рядом с рукой, а не внутри неё.
    [SerializeField] Transform handSphere;
    [SerializeField] Transform handSphereAchor;
    [SerializeField] Transform handSphereLeft;
    [SerializeField] Transform handSphereAchorLeft;

    GameController game;
    VRCPlayerApi player;
    RaycastHit[] raycastHits;

    public Transform GetRightHandSphereAchor => handSphereAchor;
    public Transform GetLeftHandSphereAchor => handSphereAchorLeft;

    public float AvatarEyeHeightAsMeters { get; private set; }

    /// <summary> Позиция аватара (Y на полу). </summary>
    public Vector3 AvatarPos { get; private set; }
    /// <summary> Позиция аватара в глазах (камере) игрока. </summary>
    public Vector3 AvatarPosAtEyes { get; private set; }
    public Quaternion AvatarRotate { get; private set; }
    public Vector3 HeadPos { get; private set; }
    public Quaternion HeadRotate { get; private set; }
    public Vector3 LeftHandPos { get; private set; }
    public Quaternion LeftHandRotate { get; private set; }
    public Vector3 RightHandPos { get; private set; }
    public Quaternion RightHandRotate { get; private set; }

    // Input: https://creators.vrchat.com/worlds/udon/input-events/#inputjump

    /// <summary> A grip button on VR controllers was pressed. </summary>
    public bool LeftInputGrabWasPressed { get; private set; }
    /// <summary> Left-Click on Desktop, typically a grip button on VR controllers down. </summary>
    public bool LeftInputGrabDown { get; private set; }

    /// <summary> Left-Click on Desktop, typically a grip button on VR controllers was pressed. </summary>
    public bool RightInputGrabWasPressed { get; private set; }
    /// <summary> Left-Click on Desktop (always false), typically a grip button on VR controllers down. </summary>
    public bool RightInputGrabDown { get; private set; }

    /// <summary> Left-Click on Desktop, typically a trigger button on controllers was pressed. </summary>
    public bool LeftInputTriggerWasPressed { get; private set; }
    /// <summary> Left-Click on Desktop, typically a trigger button on controllers down. </summary>
    public bool LeftInputTriggerDown { get; private set; }

    /// <summary> Left-Click on Desktop, typically a trigger button on controllers was pressed. </summary>
    public bool RightInputTriggerWasPressed { get; private set; }
    /// <summary> Left-Click on Desktop, typically a trigger button on controllers down. </summary>
    public bool RightInputTriggerDown { get; private set; }

    /// <summary> -1: backward (to self), +1: forward. VR only. </summary>
    public float InputLookVerticalRightHand { get; private set; }

    public bool IsUserInVR { get; private set; }

    public UserLangEnum UserLang { get; private set; }

    /// <summary> Get local player. </summary>
    public VRCPlayerApi Player => player;

    public void Init(GameController game)
    {
        this.game = game;
        raycastHits = new RaycastHit[8];
        player = Networking.LocalPlayer;
        IsUserInVR = player.IsUserInVR();

        //UpdateLanguage();
        // пока перевод не будет сделан полностью, язык по умолчанию русский
        UserLang = UserLangEnum.Rus;
    }

    private void UpdateLanguage()
    {
        // The value is formatted in the RFC 5646 syntax. (en, ja, es, zh-CN, etc.)
        // https://gist.github.com/msikma/8912e62ed866778ff8cd
        string lang = VRCPlayerApi.GetCurrentLanguage();
        if (lang.StartsWith("ru"))
            UserLang = UserLangEnum.Rus;
        else
            UserLang = UserLangEnum.Eng;
    }

    public void SetLanguage(UserLangEnum lang)
    {
        UserLang = lang;
    }

    public void ManualUpdate()
    {
        var head = player.GetTrackingData(VRCPlayerApi.TrackingDataType.Head);
        //AvatarEyeHeightAsMeters = player.GetAvatarEyeHeightAsMeters() * eyeHeightModify;
        AvatarEyeHeightAsMeters = player.GetBonePosition(HumanBodyBones.Head).y * eyeHeightModify;

        if (IsUserInVR)
        {
            var root = player.GetTrackingData(VRCPlayerApi.TrackingDataType.AvatarRoot);
            AvatarPos = root.position;
            AvatarRotate = root.rotation;
            HeadPos = head.position;
            HeadRotate = head.rotation;

            // hand => IndexProximal
            LeftHandPos = player.GetBonePosition(HumanBodyBones.LeftIndexProximal);
            LeftHandRotate = player.GetBoneRotation(HumanBodyBones.LeftHand);

            RightHandPos = player.GetBonePosition(HumanBodyBones.RightIndexProximal);
            RightHandRotate = player.GetBoneRotation(HumanBodyBones.RightHand);

            handSphere.SetPositionAndRotation(RightHandPos, RightHandRotate);
            handSphereLeft.SetPositionAndRotation(LeftHandPos, LeftHandRotate);
        }
        else
        {
            AvatarPos = player.GetPosition();
            AvatarRotate = player.GetRotation();
            HeadPos = head.position;
            HeadRotate = head.rotation;

            var left = player.GetTrackingData(VRCPlayerApi.TrackingDataType.LeftHand);
            LeftHandPos = left.position;
            LeftHandRotate = left.rotation;

            var right = player.GetTrackingData(VRCPlayerApi.TrackingDataType.RightHand);
            RightHandPos = right.position;
            RightHandRotate = right.rotation;
        }

        AvatarPosAtEyes = AvatarPos + new Vector3(0, AvatarEyeHeightAsMeters, 0);
    }

    public override void InputLookVertical(float value, UdonInputEventArgs args)
    {
        // правый стик вперёд (1) назад(-1)
        if (IsUserInVR && args.handType == HandType.RIGHT)
            InputLookVerticalRightHand = value;
    }

    /// <summary>
    /// Кидает луч от глаз локального игрока в сторону куда смотрит вернёт ближайшую точку пересечения.
    /// Если не было пересечение - возвращает конечную точку луча.
    /// </summary>
    public Vector3 RaycastFromHead()
    {
        const float MAX_DIST = 50;
        var dir = HeadRotate * Vector3.forward;
        int hitIndex = Ext.Raycast(HeadPos, dir, raycastHits, MAX_DIST, 1 << CT.LAYER_DEFAULT);

        if (hitIndex != -1)
            return raycastHits[hitIndex].point;

        return HeadPos + dir * MAX_DIST;
    }

    /// <summary>
    /// Кидает луч от глаз локального игрока в сторону куда смотрит вернёт ближайшую точку пересечения.
    /// Если не было пересечение - возвращает конечную точку луча.
    /// </summary>
    /// <param name="layer"> Default CT.LAYER_DEFAULT. </param>
    public bool TryRaycastFromHead(out RaycastHit raycastHit, int layer)
    {
        const float MAX_DIST = 50;
        var dir = HeadRotate * Vector3.forward;
        int hitIndex = Ext.Raycast(HeadPos, dir, raycastHits, MAX_DIST, layer == CT.LAYER_ALL ? CT.LAYER_ALL : 1 << layer);

        if (hitIndex == -1)
        {
            raycastHit = default;
            return false;
        }

        raycastHit = raycastHits[hitIndex];
        return true;
    }

    /// <param name="layer"> Default CT.LAYER_DEFAULT. </param>
    /// <param name="maxDist"> Default 50. </param>
    public bool TryRaycastFromHand(bool rightHand, out RaycastHit raycastHit, int layer, float maxDist)
    {
        Vector3 pos = rightHand ? RightHandPos : LeftHandPos;
        Quaternion rot = rightHand ? RightHandRotate : LeftHandRotate;

        Vector3 dir = rot * Quaternion.Euler(-90, 0, 0) * Vector3.forward;
        int hitIndex = Ext.Raycast(pos, dir, raycastHits, maxDist, layer == CT.LAYER_ALL ? CT.LAYER_ALL : 1 << layer);

        if (hitIndex == -1)
        {
            raycastHit = default;
            return false;
        }

        raycastHit = raycastHits[hitIndex];
        return true;
    }

    public void Teleport(Vector3 teleportPos)
    {
        player.TeleportTo(teleportPos, HeadRotate);
    }

    // вызывать в конце метода Update в контролере
    public void PostUpdate()
    {
        LeftInputGrabWasPressed = false;
        RightInputGrabWasPressed = false;
        LeftInputTriggerWasPressed = false;
        RightInputTriggerWasPressed = false;
    }

    public override void InputGrab(bool value, UdonInputEventArgs args)
    {
        if (args.handType == HandType.LEFT)
        {
            LeftInputGrabDown = args.boolValue;
            if (args.boolValue)
                LeftInputGrabWasPressed = true;
        }
        else
        {
            RightInputGrabDown = args.boolValue;
            if (args.boolValue)
                RightInputGrabWasPressed = true;
        }
    }

    public override void InputUse(bool value, UdonInputEventArgs args)
    {
        if (args.handType == HandType.LEFT)
        {
            LeftInputTriggerDown = args.boolValue;
            if (args.boolValue)
                LeftInputTriggerWasPressed = true;
        }
        else
        {
            RightInputTriggerDown = args.boolValue;
            if (args.boolValue)
                RightInputTriggerWasPressed = true;
        }
    }

}
