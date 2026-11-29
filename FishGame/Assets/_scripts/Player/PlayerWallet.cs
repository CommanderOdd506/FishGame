using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour, ISaveable
{
    public static PlayerWallet instance;
    [SerializeField] public int coinAmount;
    [SerializeField] int reputationAmount;

    public event Action<int> CoinsChanged;
    public event Action<int> ReputationChanged;

    public int CoinAmount => coinAmount;
    public int ReputationAmount => reputationAmount;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    // coins stuff

    public bool TryAdd(int amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        ChangeCoins(amount);
        return true;
    }

    public bool TrySpend(int amount)
    {
        if (!CanAfford(amount))
        {
            return false;
        }

        ChangeCoins(-amount);
        return true;
    }

    public bool CanAfford(int amount)
    {
        return amount > 0 && amount <= coinAmount;
    }

    public void ChangeCoins(int amount)
    {
        coinAmount += amount;
        AudioManager.instance.PlayOneShot(8);
        SaveSystem.instance.SaveGame();
        CoinsChanged?.Invoke(coinAmount);
    }

    // reputation

    public bool TryAddReputation(int amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        ChangeReputation(amount);
        return true;
    }

    public bool TrySpendReputation(int amount)
    {
        if (!CanAffordReputation(amount))
        {
            return false;
        }

        ChangeReputation(-amount);
        return true;
    }

    public bool CanAffordReputation(int amount)
    {
        return amount > 0 && amount <= reputationAmount;
    }

    public void ChangeReputation(int amount)
    {
        reputationAmount += amount;
        //AudioManager.instance.PlayOneShot(9);
        SaveSystem.instance.SaveGame();
        ReputationChanged?.Invoke(reputationAmount);
    }

    // testing

    public void TestSell(int amount)
    {
        TryAdd(amount);
    }

    public void TestAddReputation(int amount)
    {
        TryAddReputation(amount);
    }

    // saving

    public void Save(SaveData saveData)
    {
        saveData.coins = coinAmount;
        saveData.reputation = reputationAmount;
    }

    public void Load(SaveData saveData)
    {
        coinAmount = saveData.coins;
        reputationAmount = saveData.reputation;
        CoinsChanged?.Invoke(coinAmount);
        ReputationChanged?.Invoke(reputationAmount);
    }
}