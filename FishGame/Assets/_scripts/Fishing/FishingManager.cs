using System;
using System.Collections.Generic;
using UnityEngine;
public class FishingManager : MonoBehaviour, ISaveable
{
    public static FishingManager instance;

    [Header("Inventory")]
    public FishInventory inventory;

    public MonoBehaviour inputObject;
    private IInputSource inputSource;
    public int defaultInventoryCap = 5;

    public FishData[] allFishData;

    public FishData[] tier1Fish;
    public FishData[] tier2Fish;
    public FishData[] tier3Fish;

    public FishData[] casinoFish;

    [Header("Star Fish")]
    public float starPriceMultiplier = 1.3f;
    [Range(0f, 1f)] public float starChance = 0.1f;

    [Header("Minigame")]
    public MonoBehaviour mingameObject;
    public IFishingMinigame minigame;

    //Events
    public event Action EnteredHotspot;
    public event Action LeftHotspot;
    public event Action<FishData, FishVariant> FishCaught;

    public event Action<bool> FishingStateChanged;
    public event Action FishingStopped;

    FishingHotspot currentHotspot;

    bool isFishing;
    bool canFish;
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
        inputSource = (IInputSource)inputObject;
        minigame = (IFishingMinigame)mingameObject;
        if (inventory == null)
        {
            inventory = new FishInventory();
        }

    }

    // Update is called once per frame
    void Update()
    {
        InputState input = inputSource.ReadInput();
        if (canFish && !isFishing && input.StartFishing)
        {
            StartFishing();
        }
    }

    void StopFishing()
    {
        if (isFishing)
        {
            isFishing = false;
            FishingStateChanged?.Invoke(false);
            FishingStopped?.Invoke();
        }

    }
    public void StartFishing()
    {
        if (!isFishing && canFish)
        {
            isFishing = true;
            minigame.StartMinigame();
            minigame.Finished += HandleMinigameCompletion;
            AudioManager.instance.PlayOneShot(0);
            FishingStateChanged?.Invoke(true);
        }
    }

    public void AddFish(int amount, FishData fish = null, FishVariant variant = FishVariant.Normal)
    {
        if (fish == null)
        {
            for (int i = 0; i < amount; i++)
            {
                inventory.TryAddFish(allFishData[UnityEngine.Random.Range(0, allFishData.Length)], variant, 1);
            }
        }
        else
        {
            inventory.TryAddFish(fish, variant, 1);
        }
    }

    public void HandleMinigameCompletion(bool conclusion)
    {

        if (conclusion)
        {
            Debug.Log("Success");
            FishData fishToAdd = currentHotspot.fish[UnityEngine.Random.Range(0, currentHotspot.fish.Length)];
            FishVariant caughtVariant = UnityEngine.Random.value < starChance ? FishVariant.Star : FishVariant.Normal;
            if (caughtVariant == FishVariant.Star)
            {
                AudioManager.instance.PlayOneShot(16);
            }
            else
            {
                AudioManager.instance.PlayOneShot(15);
            }
            inventory.TryAddFish(fishToAdd, caughtVariant, 1);
            FishCaught?.Invoke(fishToAdd, caughtVariant);
        }
        else
        {
            AudioManager.instance.PlayOneShot(14);
            Debug.Log("Fail");
        }
        StopFishing();
        minigame.Finished -= HandleMinigameCompletion;
    }
    public void SetHotspot(bool playerCollided, FishingHotspot hotspot)
    {
        canFish = playerCollided;
        // left
        if (!playerCollided)
        {
            LeftHotspot?.Invoke();
            StopFishing();
            minigame.Abort();
            currentHotspot = null;
        }
        else // entered
        {
            EnteredHotspot?.Invoke();
            currentHotspot = hotspot;
        }
    }

    public FishInventory GetFishInventory()
    {
        if (inventory == null)
        {
            inventory = new FishInventory();
            return inventory;
        }
        return inventory;
    }

    public void Save(SaveData saveData)
    {
        Fish[] currentFish = inventory.GetAllFish();
        saveData.fishSaveEntries = new FishSaveEntry[currentFish.Length];

        for (int i = 0; i < currentFish.Length; i++)
        {
            saveData.fishSaveEntries[i] = new FishSaveEntry
            {
                fishId = currentFish[i].data.id,
                variant = currentFish[i].variant,
                count = currentFish[i].count
            };
        }
        saveData.fishInventoryCap = inventory.inventoryCap;
    }


    public void Load(SaveData saveData)
    {
        if (saveData.fishSaveEntries == null) // new game or reset
        {
            GetFishInventory().RestoreFromSave(new List<Fish>(), defaultInventoryCap);
            return;
        }

        List<Fish> loadedFish = new List<Fish>();
        foreach (FishSaveEntry entry in saveData.fishSaveEntries)
        {
            FishData matchingData = FindFishDataById(entry.fishId);
            if (matchingData == null)
            {
                Debug.LogWarning("No FishData found with id: " + entry.fishId);
                continue;
            }
            loadedFish.Add(new Fish(matchingData, entry.variant, entry.count));
        }

        int capToUse = saveData.fishInventoryCap > 0 ? saveData.fishInventoryCap : inventory.inventoryCap;
        GetFishInventory().RestoreFromSave(loadedFish, capToUse);
    }

    public FishData FindFishDataById(string fishId)
    {
        foreach (FishData fishData in allFishData)
        {
            if (fishData.id == fishId) return fishData;
        }
        return null;
    }
}