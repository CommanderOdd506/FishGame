using UnityEngine;

public class DebugMenu : MonoBehaviour
{
    public PlayerWallet playerWallet;

    public void OpenDevMenu()
    {
        UIManager.Instance.ShowScreen(ScreenID.Dev);
    }

    public void OpenDockMenu()
    {
        UIManager.Instance.ShowScreen(ScreenID.Dock);
    }

    public void Save()
    {
        SaveSystem.instance.SaveGame();
    }
    public void AddStarFish(int amount)
    {
        FishingManager.instance.AddFish(amount, null, FishVariant.Star);
    }
    public void ClearSave()
    {
        SaveSystem.instance.ResetGame();
    }

    public void ChangeCoins(int amount)
    {
        playerWallet.ChangeCoins(amount);
    }

    public void ChangeReputation(int amount)
    {
        playerWallet.ChangeReputation(amount);
    }

    public void ChangeFish(int amount)
    {
        FishingManager.instance.AddFish(amount);
    }

    public void AddTier1Fish(int amount)
    {
        FishData data = FishingManager.instance.tier1Fish[UnityEngine.Random.Range(0, FishingManager.instance.tier1Fish.Length)];

        FishingManager.instance.AddFish(amount, data);
    }

    public void AddTier2Fish(int amount)
    {


        FishData data = FishingManager.instance.tier2Fish[UnityEngine.Random.Range(0, FishingManager.instance.tier2Fish.Length)];

        FishingManager.instance.AddFish(amount, data);
    }

    public void AddTier3Fish(int amount)
    {
        FishData data = FishingManager.instance.tier3Fish[UnityEngine.Random.Range(0, FishingManager.instance.tier3Fish.Length)];

        FishingManager.instance.AddFish(amount, data);
    }

    public void UnlockAllAugments()
    {
        AugmentManager.Instance.DebugUnlockAllAugments();
    }

    public void UnlockFullUpgrades()
    {
        AugmentManager.Instance.DebugUnlockEverything();
    }
    public void TeleportToBiome(int biomeIndex)
    {
        DockSpawnManager.Instance.TeleportToBiome(biomeIndex);
    }
    public void ExitDockMenu()
    {
        DockSpawnManager.Instance.ReturnToLastDock();
    }
}