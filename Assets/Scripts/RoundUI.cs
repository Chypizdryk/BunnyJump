using FishNet;
using TMPro;
using UnityEngine;

public class RoundUI : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text winnerText;
    [SerializeField] private TMP_Text myScoreText;
    [SerializeField] private TMP_Text otherScoreText;

    private void Update()
    {
        RoundManager rm = RoundManager.Instance;
        if (rm == null) return;
        
        if (rm.SecondsLeft.Value > 0 && !rm.RoundOver.Value)
            timerText.text = rm.SecondsLeft.Value.ToString();
        else
            timerText.text = "";
        
        resultPanel.SetActive(rm.RoundOver.Value);
        if (!rm.RoundOver.Value) return;
        
        int myCoins = 0;
        int otherCoins = 0;

        PlayerGold[] players = FindObjectsByType<PlayerGold>(FindObjectsSortMode.None);
        foreach (PlayerGold p in players)
        {
            if (p.IsOwner) myCoins = p.Gold.Value;
            else otherCoins = p.Gold.Value;
        }
        
        int myId = InstanceFinder.ClientManager.Connection.ClientId;
        winnerText.text = (rm.WinnerId.Value == myId) ? "Du hast gewonnen!" : "Du hast verloren!";

        myScoreText.text = "Du: " + myCoins + " Coins";
        otherScoreText.text = "Gegner: " + otherCoins + " Coins";
    }
}