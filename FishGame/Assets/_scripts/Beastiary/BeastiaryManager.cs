using System;
using System.Collections.Generic;
using UnityEngine;
public class BeastiaryManager : MonoBehaviour, ISaveable
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static BeastiaryManager instance;
    public HashSet<FishData> caughtFish = new HashSet<FishData>();

    public event Action<FishData> NewFishCaught;
    public event Action BeastiaryLoaded;
    public event Action BeastiaryComplete;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        FishingManager.instance.inventory.OnChanged += Inventory_OnChanged;
    }

    private void Inventory_OnChanged(FishInventory changedInventory)
    {
        foreach (Fish fish in changedInventory.GetAllFish())
        {
            CatchFish(fish.data);
        }
    }

    private void OnDisable()
    {
        FishingManager.instance.inventory.OnChanged -= Inventory_OnChanged;
    }
    public void CatchFish(FishData fish)
    {
        if (caughtFish.Contains(fish))
        {
            return;
        }

        if (caughtFish.Count + 1 == FishingManager.instance.allFishData.Length)
        {
            BeastiaryComplete?.Invoke();
        }

        caughtFish.Add(fish);
        NewFishCaught?.Invoke(fish);

        Debug.Log(fish);
    }

    public void Save(SaveData saveData)
    {
        saveData.caughtFishIds = new string[caughtFish.Count];
        int index = 0;
        foreach (FishData fishData in caughtFish)
        {
            saveData.caughtFishIds[index] = fishData.id;
            index++;
        }
    }

    public void Load(SaveData saveData)
    {
        caughtFish.Clear(); // so ResetGame wipes the bestiary too

        if (saveData.caughtFishIds != null)
        {
            foreach (string fishId in saveData.caughtFishIds)
            {
                FishData matchingFish = FishingManager.instance.FindFishDataById(fishId);
                if (matchingFish != null) caughtFish.Add(matchingFish);
            }
        }

        BeastiaryLoaded?.Invoke();
    }
}
