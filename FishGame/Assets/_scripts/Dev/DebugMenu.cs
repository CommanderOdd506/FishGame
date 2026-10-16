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

    public void ClearSave()
    {
        SaveSystem.instance.ResetGame();
    }

    public void ChangeCoins(int amount)
    {
        playerWallet.ChangeCoins(amount);
    }

    public void ChangeFish(int amount)
    {
        FishingManager.instance.AddFish(amount);
    }
}