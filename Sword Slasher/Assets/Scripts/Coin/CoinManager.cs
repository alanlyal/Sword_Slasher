
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    [Header("Coin Balance")]

    [SerializeField] private int coinAmount = 0;
    [SerializeField] private int startingCoins = 0;
    [SerializeField] private TMPro.TMP_Text coinCountTxt;

    private static CoinManager instance;
    public static CoinManager Instance
    {
        get
        {
            if (instance != null) { return instance; }
            instance = FindAnyObjectByType(typeof(CoinManager)) as CoinManager;
            if (instance == null) { Debug.Log("CoinManager not found"); }

            return instance;
        }
    }

    public void Start()
    {

        UpdateCoinCount();
    }

    public void AddCoins(int amount)
    {
        if (amount <= 0)
        {
            return;
        }
        coinAmount += amount;
        Debug.Log($"{amount} coins was given | new total: {coinAmount}");
        UpdateCoinCount();
    }
    public bool SpendCoins(int amount)
    {
        if (amount <= 0)
        {
            return false;
        }
        if (coinAmount < amount)
        {
            return false;
        }
        coinAmount -= amount;
        Debug.Log($"{amount} coins subtracted | new total: {coinAmount} ");
        UpdateCoinCount();
        return true;
    }
    public void UpdateCoinCount()
    {
        if (coinCountTxt != null)
        {
            coinCountTxt.text = "coins: " + coinAmount;
        }
    }
    public int GetCoins()
    {
        return coinAmount;
    }
    public void SetCoins(int amount)
    {
        coinAmount = Mathf.Max(0, amount);
        UpdateCoinCount();
    }
    public void ResetCoins()
    {
        SetCoins(startingCoins);
    }
}
