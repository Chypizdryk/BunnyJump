using FishNet.Object;
using UnityEngine;

public class BreakablePlatform : NetworkBehaviour
{
    [SerializeField] float breakDelay = 0.16f;
    bool breaking;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!IsServerInitialized || breaking)
            return;
        
        if (!collision.gameObject.CompareTag("Player"))
            return;

        if (collision.transform.position.y <= transform.position.y)
            return;

        breaking = true;
        Invoke(nameof(DoDespawn), breakDelay);
    }

    void DoDespawn()
    {
        if (IsServerInitialized)
            Despawn();
    }
}