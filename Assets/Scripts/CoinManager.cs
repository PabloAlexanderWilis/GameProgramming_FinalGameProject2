using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance; //singleton for global access

    public TextMeshProUGUI TxtCoin;

    private int totalCoins;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Keep this if managers need to persist
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddCoin(int amount)
    {
        totalCoins += amount;
        Debug.Log("Coin: " + totalCoins);
        TxtCoin.text = totalCoins.ToString();
    }

    // Enhanced reset method
    public void ResetCoins()
    {
        totalCoins = 0;
        if (TxtCoin != null)
        {
            TxtCoin.text = "0";
        }
    }

    // Method to force reset everything
    public void ForceReset()
    {
        ResetCoins();
    }
}