public class Quest
{
    public FishData[] requiredFish;
    public int reputationReward;
    public int coinReward;

    public bool TryFinishQuest(FishInventory inventory)
    {
        int requiredCount = requiredFish.Length;
        int count = 0;

        foreach (FishData fish in requiredFish)
        {
            if (inventory.ContainsFish(fish)) count++;
        }

        if (count >= requiredCount)
        {
            RemoveFishFromInventory(inventory);
            return true;
        }


        return false;
    }

    private void RemoveFishFromInventory(FishInventory inventory)
    {
        foreach (FishData fish in requiredFish)
        {
            inventory.RemoveFish(fish);
        }
    }

    public Quest(FishData[] fish, int reputationReward, int coinAmount)
    {
        requiredFish = fish;
        this.reputationReward = reputationReward;
        coinReward = coinAmount;
    }


}
