using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public PlayerWallet playerWallet;
    public ShopInspectPanel shopInspectPanel; // ADDED: so selling everything can clear the inspect panel

    public void SellAllFish()
    {
        Fish[] allFish = FishingManager.instance.inventory.GetAllFish();

        if (allFish == null) return;

        foreach (var fish in allFish)
        {
            playerWallet.TryAdd(fish.Price * fish.count);
        }
        FishingManager.instance.inventory.RemoveAllFish();

        // ADDED: nothing left to inspect
        if (shopInspectPanel != null) shopInspectPanel.HidePanel();
    }
}