using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI coinText;

    public const int allCoin = 6; //關卡總金幣數

    public static int sessionCoins = 0; // 這次遊玩、已過關的關卡吃到的金幣
    int coins = 0;                      // 這一關目前吃到的金幣
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        coinText.text = "Coins " + (sessionCoins + coins) + " / " + allCoin;
    }

    public void AddCoin()
    {
        coins++;
    }
    public void LevelClear()
    {
        sessionCoins += coins;   // 過關才把這關的金幣算進去
    }
}
