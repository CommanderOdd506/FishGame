using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    [SerializeField] public int coinAmount;
    public event Action<int> CoinsChanged;
    public int CoinAmount => coinAmount;
    public bool TryAdd(int amount)
    {
        if (amount <= 0)
        {
            return false;
        }
        else
        {
            coinAmount += amount;
            CoinsChanged?.Invoke(coinAmount);
            Debug.Log(coinAmount);
            return true;
        }
    }

    public bool TrySpend(int amount)
    {
        if (amount <= 0 || amount > coinAmount)
        {
            return false;
        }
        else
        {
            coinAmount -= amount;
            CoinsChanged?.Invoke(coinAmount);
            return true;
        }
    }

    public bool CanAfford(int amount)
    {
        if (amount <= 0 || amount > coinAmount)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public void TestSell(int amount)
    {
        TryAdd(5);
    }
}
