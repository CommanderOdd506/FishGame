using UnityEngine;
using System;
public class QuestManager : MonoBehaviour
{
    public static QuestManager instance;

    private Quest activeQuest1;
    private Quest activeQuest2;

    public Quest Quest1 => activeQuest1;
    public Quest Quest2 => activeQuest2;

    public event Action<Quest> OnQuest1Updated;
    public event Action<Quest> OnQuest2Updated;

    public FishData[] testFish;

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
        }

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
                PlayerWallet.instance.TryAddReputation(activeQuest1.reputationReward);
                PlayerWallet.instance.TryAdd(activeQuest1.coinReward);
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
        int reputationAmount = UnityEngine.Random.Range(10, 26);
        int coinAmount = UnityEngine.Random.Range(10, 26);
        int fishAmount = UnityEngine.Random.Range(1, fishCountMax + 1);

        FishData[] newFish;

        
        Quest newQuest = new Quest(testFish, reputationAmount, coinAmount);

        if (questSlot == 1)
        {
            activeQuest1 = newQuest;
            OnQuest1Updated?.Invoke(activeQuest1);
        }

        if(questSlot == 2)
        {
            activeQuest2 = newQuest;
            OnQuest2Updated?.Invoke(activeQuest2);
        }
    }
}
