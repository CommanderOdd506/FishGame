using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public PlayerWallet playerWallet;
    public void SellAllFish()
    {
        Fish[] allFish = FishingManager.instance.inventory.GetAllFish();

        if (allFish == null) return;

        foreach (var fish in allFish)
        {
            playerWallet.TryAdd(fish.data.price * fish.count);
            FishingManager.instance.inventory.RemoveAllFish();
        }
    }
}
