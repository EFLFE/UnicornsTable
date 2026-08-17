using UdonSharp;

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class ArrowNetData : UdonSharpBehaviour
{
    public byte NetID;
    public UdonSharpBehaviour TargetObject;
    public string NameOfMethod;

    public void Init(byte netID, UdonSharpBehaviour targetObject, string nameOfMethod)
    {
        NetID = netID;
        TargetObject = targetObject;
        NameOfMethod = nameOfMethod;
    }
}
