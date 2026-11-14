using System;
using System.Linq;
using UnityEngine;
public class QuestManager : MonoBehaviour, ISaveable
{
    public static QuestManager instance;

    private Quest activeQuest1;
    private Quest activeQuest2;

    public Quest Quest1 => activeQuest1;
    public Quest Quest2 => activeQuest2;

    public event Action<Quest> OnQuest1Updated;
    public event Action<Quest> OnQuest2Updated;

    public FishData[] testFish;

    public QuestDisplayPanel[] displayPanels;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

    }

    private void Start()
    {

        if (activeQuest1 == null)
        {
            MakeNewQuest(1);
        }

        if (activeQuest2 == null)
        {
            MakeNewQuest(2);
        }
    }
    public bool TryTurnInQuest(int questSlot)
    {
        if (questSlot == 1)
        {
            FishInventory fishInventory = FishingManager.instance.GetFishInventory();
            if (activeQuest1.TryFinishQuest(fishInventory))
            {
                PlayerWallet.instance.TryAddReputation(activeQuest1.reputationReward);
                PlayerWallet.instance.TryAdd(activeQuest1.coinReward);
                MakeNewQuest(1);
                return true;
            }
            else
            {
                return false;
            }
        }
        else if (questSlot == 2)
        {
            FishInventory fishInventory = FishingManager.instance.GetFishInventory();
            if (activeQuest2.TryFinishQuest(fishInventory))
            {
                PlayerWallet.instance.TryAddReputation(activeQuest2.reputationReward);
                PlayerWallet.instance.TryAdd(activeQuest2.coinReward);
                MakeNewQuest(2);
                return true;
            }
            else
            {
                return false;
            }
        }
        return false;
    }

    private void MakeNewQuest(int questSlot, int fishCountMax = 2, int fishTier = 1)
    {
        int fishAmount = UnityEngine.Random.Range(1, fishCountMax + 1);

        int reputationAmount = fishTier * 15;
        reputationAmount += (fishAmount - 1) * 2;
        //int coinAmount = UnityEngine.Random.Range(10, 26);    



        LicenseType currentLicense = LicenseManager.instance.CurrentLicense;

        FishData[] requiredFish = new FishData[fishAmount];

        switch (currentLicense)
        {
            case LicenseType.Starter:
                requiredFish = GetQuestFishList(1, fishAmount);
                break;
            case LicenseType.Basic:
                requiredFish = GetQuestFishList(2, fishAmount);
                break;
            case LicenseType.Intermediate:
                requiredFish = GetQuestFishList(3, fishAmount);
                break;
            case LicenseType.Expert:
                requiredFish = GetQuestFishList(3, fishAmount);
                break;
            default:
                requiredFish = GetQuestFishList(1, fishAmount);
                break;
        }


        int coinAmount = 0;

        foreach (var fish in requiredFish)
        {
            coinAmount += fish.price;
        }

        coinAmount /= 2;

        Quest newQuest = new Quest(requiredFish, reputationAmount, coinAmount);

        if (questSlot == 1)
        {
            activeQuest1 = newQuest;
            OnQuest1Updated?.Invoke(activeQuest1);
        }

        if (questSlot == 2)
        {
            activeQuest2 = newQuest;
            OnQuest2Updated?.Invoke(activeQuest2);
        }
    }

    FishData[] GetQuestFishList(int tier, int fishCount)
    {
        FishData[] newList = new FishData[fishCount];
        FishData[] tieredFishPool;

        switch (tier)
        {
            case 1:
                tieredFishPool = FishingManager.instance.tier1Fish;
                break;
            case 2:
                tieredFishPool = FishingManager.instance.tier2Fish;
                break;
            case 3:
                tieredFishPool = FishingManager.instance.tier3Fish;
                break;
            default:
                tieredFishPool = FishingManager.instance.tier1Fish;
                break;
        }


        for (int i = 0; i < fishCount; i++)
        {
            int fishIndex = UnityEngine.Random.Range(0, tieredFishPool.Length);

            FishData newFish = tieredFishPool[fishIndex];

            while (newList.Contains(newFish))
            {
                int newIndex = UnityEngine.Random.Range(0, tieredFishPool.Length);

                newFish = tieredFishPool[newIndex];
            }

            newList[i] = newFish;
        }

        return newList;
    }

    //save system
    public void Save(SaveData saveData)
    {
        saveData.quest1 = MakeSaveEntry(activeQuest1);
        saveData.quest2 = MakeSaveEntry(activeQuest2);
    }

    public void Load(SaveData saveData)
    {
        activeQuest1 = LoadQuestFromEntry(saveData.quest1);
        activeQuest2 = LoadQuestFromEntry(saveData.quest2);

        foreach (QuestDisplayPanel displayPanel in displayPanels)
        {
            displayPanel.afterInitialization = false;
        }

        // no saved quest (new game, reset, or old save) -> make a fresh one
        if (activeQuest1 == null) MakeNewQuest(1);
        else OnQuest1Updated?.Invoke(activeQuest1);

        if (activeQuest2 == null) MakeNewQuest(2);
        else OnQuest2Updated?.Invoke(activeQuest2);
    }

    QuestSaveEntry MakeSaveEntry(Quest quest)
    {
        if (quest == null) return null;

        QuestSaveEntry entry = new QuestSaveEntry();
        entry.fishIds = new string[quest.requiredFish.Length];
        for (int i = 0; i < quest.requiredFish.Length; i++)
        {
            entry.fishIds[i] = quest.requiredFish[i].id;
        }
        entry.reputationReward = quest.reputationReward;
        entry.coinReward = quest.coinReward;
        return entry;
    }

    Quest LoadQuestFromEntry(QuestSaveEntry entry)
    {
        if (entry == null || entry.fishIds == null || entry.fishIds.Length == 0) return null;

        FishData[] requiredFish = new FishData[entry.fishIds.Length];
        for (int i = 0; i < entry.fishIds.Length; i++)
        {
            FishData matchingFish = FishingManager.instance.FindFishDataById(entry.fishIds[i]);
            if (matchingFish == null) return null; // fish no longer exists, so a fresh quest gets made instead
            requiredFish[i] = matchingFish;
        }
        return new Quest(requiredFish, entry.reputationReward, entry.coinReward);
    }
}