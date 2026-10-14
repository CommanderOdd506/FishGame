using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour, ISaveable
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
            ChangeCoins(amount);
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
            ChangeCoins(amount);

            return true;
        }
    }

    private void ChangeCoins(int amount)
    {
        coinAmount += amount;
        SaveSystem.instance.SaveGame();
        CoinsChanged?.Invoke(coinAmount);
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

    public void Save(SaveData saveData)
    {
        saveData.coins = coinAmount;
        CoinsChanged?.Invoke(coinAmount);
    }

    public void Load(SaveData saveData)
    {
        coinAmount = saveData.coins;
        CoinsChanged?.Invoke(coinAmount);
    }
}
