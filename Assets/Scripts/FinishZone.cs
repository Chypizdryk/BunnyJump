using FishNet;
using UnityEngine;

public class FinishZone : MonoBehaviour
{
    private bool someoneFinished = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!InstanceFinder.IsServerStarted)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (someoneFinished)
            return;

        someoneFinished = true;
        
        Debug.Log("Finished player");
    }
}