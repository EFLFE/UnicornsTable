using TMPro;
using UdonSharp;
using UnityEngine;
using VRC.SDK3.UdonNetworkCalling;
using VRC.SDKBase;
using VRC.Udon.Common.Interfaces;

[UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
public class NetTest : UdonSharpBehaviour
{
    [SerializeField] TextMeshProUGUI text;

    private void Start()
    {
        if (Networking.LocalPlayer.isMaster)
            text.text = "MASTER\n";
        else
            text.text = "";
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha0))
            text.text = "";

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            var bytes = new byte[byte.MaxValue];
            bytes[0] = (byte)Random.Range(0, byte.MaxValue);
            bytes[bytes.Length - 1] = (byte)Random.Range(0, byte.MaxValue);

            text.text += $"\nSEND: {bytes[0]}..{bytes[bytes.Length - 1]}; len={bytes.Length}";
            SendCustomNetworkEvent(NetworkEventTarget.Others, nameof(GetBytes), bytes);
        }
    }

    [NetworkCallable]
    public void GetBytes(byte[] bytes)
    {
        if (bytes == null)
        {
            text.text += "\nGET: bytes NULL";
            return;
        }
        if (bytes.Length == 0)
        {
            text.text += "\nGET: bytes EMPTY";
            return;
        }

        text.text += $"\nGET: {bytes[0]}..{bytes[bytes.Length - 1]}; len={bytes.Length}";
    }

}
