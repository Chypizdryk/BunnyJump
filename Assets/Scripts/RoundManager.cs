using System.Collections.Generic;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using UnityEngine;

public class RoundManager : NetworkBehaviour
{
    public static RoundManager Instance;

    public readonly SyncVar<int> SecondsLeft = new SyncVar<int>(); 
    public readonly SyncVar<bool> RoundOver = new SyncVar<bool>();
    public readonly SyncVar<int> WinnerId = new SyncVar<int>();

    [SerializeField] private float countdownTime = 10f;

    private List<int> finishedIds = new List<int>();
    private float timer;
    private bool countdownRunning;

    private void Awake()
    {
        Instance = this;
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        WinnerId.Value = -1; 
    }
    
    [Server]
    public void PlayerFinished(PlayerGold player)
    {
        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        if (movement != null)
            movement.finished = true;
        
        if (RoundOver.Value) 
            return;

        int id = player.OwnerId;
        if (finishedIds.Contains(id)) 
            return; 
        
        finishedIds.Add(id);

        if (finishedIds.Count == 1)
        {
            player.AddGold(50);  
            countdownRunning = true;    
            timer = countdownTime;
        }
        
        int playerCount = FindObjectsByType<PlayerGold>(FindObjectsSortMode.None).Length;
        if (finishedIds.Count >= playerCount)
            EndRound();
    }

    private void Update()
    {
        if (!IsServerInitialized) return;
        if (!countdownRunning || RoundOver.Value) return;

        timer -= Time.deltaTime;
        SecondsLeft.Value = Mathf.CeilToInt(timer);

        if (timer <= 0f)
            EndRound();
    }

    [Server]
    private void EndRound()
    {
        RoundOver.Value = true;
        countdownRunning = false;
        SecondsLeft.Value = 0;
        
        PlayerGold[] players = FindObjectsByType<PlayerGold>(FindObjectsSortMode.None);
        PlayerGold best = null;

        foreach (PlayerGold p in players)
        {
            if (best == null || p.Gold.Value > best.Gold.Value)
                best = p;
            else if (p.Gold.Value == best.Gold.Value && finishedIds.Count > 0 && p.OwnerId == finishedIds[0])
                best = p;
        }

        if (best != null)
            WinnerId.Value = best.OwnerId;
    }
}