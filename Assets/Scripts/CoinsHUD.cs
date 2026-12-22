using TMPro;
using UnityEngine;

public class CoinsHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text myCoins;

    private void Update()
    {
        PlayerGold[] players = FindObjectsByType<PlayerGold>(FindObjectsSortMode.None);

        foreach (PlayerGold p in players)
        {
            if (p.IsOwner) 
                myCoins.text = "" + p.Gold.Value;
        }
    }
}