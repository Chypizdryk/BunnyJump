using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

public class PlayerGold : NetworkBehaviour
{
    public readonly SyncVar<int> Gold = new SyncVar<int>();

    [Server] 
    public void AddGold(int amount)
    {
        Gold.Value = Mathf.Max(0, Gold.Value + amount);  
    }
}