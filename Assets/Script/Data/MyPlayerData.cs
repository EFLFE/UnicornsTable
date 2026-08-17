using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

// VRCPlayerApi like data
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class MyPlayerData : UdonSharpBehaviour
{
    /// <summary> VRCPlayerApi (null if bot). </summary>
    public VRCPlayerApi PlayerApi { get; private set; }

    public ushort PlayerID { get; private set; }
    public string DisplayName { get; private set; }
    public bool IsLocal { get; private set; }
    public bool IsBot { get; private set; }

    public void Init(VRCPlayerApi playerApi)
    {
        if (playerApi.playerId > ushort.MaxValue)
        {
            Debug.LogWarning("playerApi.playerId = " + playerApi.playerId.ToString());
            PlayerID = (ushort)(playerApi.playerId % ushort.MaxValue);
        }
        else
        {
            PlayerID = (ushort)playerApi.playerId;
        }

        PlayerApi = playerApi;
        IsLocal = playerApi.isLocal;
        DisplayName = playerApi.displayName;
    }

    public void InitBot(ushort playerID, string displayName)
    {
        PlayerID = playerID;
        DisplayName = displayName;
        IsBot = true;
    }
}
