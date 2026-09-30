using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public void SellAllFish(FishInventory inventory)
    {
        if (inventory == null) return;

        Fish[] allFish = inventory.GetAllFish();

        if (allFish == null) return;

        foreach (var fish in inventory.GetAllFish())
        {

        }
    }
}
