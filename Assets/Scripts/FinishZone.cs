using FishNet;
using UnityEngine;

public class FinishZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!InstanceFinder.IsServerStarted) return; 
        if (!other.CompareTag("Player")) return;

        PlayerGold gold = other.GetComponent<PlayerGold>();
        if (gold == null) return;

        if (RoundManager.Instance != null)
            RoundManager.Instance.PlayerFinished(gold);
    }
}