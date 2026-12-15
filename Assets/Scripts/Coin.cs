using FishNet.Object;
using UnityEngine;

public class Coin : NetworkBehaviour
{
    private bool taken = false;  

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServerInitialized)
            return;  
        if (taken)
            return;
        if (!other.CompareTag("Player"))
            return;  

        PlayerGold gold = other.GetComponent<PlayerGold>();
        if (gold == null)
            return;

        taken = true;
        gold.AddGold(10);
        Despawn();
    }
}