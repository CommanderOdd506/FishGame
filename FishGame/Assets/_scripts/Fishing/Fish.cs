
using UnityEngine;
public enum FishVariant { Normal, Star }
public class Fish
{
    public FishData data;
    public FishVariant variant;
    public int count;
    public int Price
    {
        get
        {
            if (variant == FishVariant.Star)
                return Mathf.RoundToInt(data.price * FishingManager.instance.starPriceMultiplier);

            return data.price;
        }
    }
    public Fish(FishData data, FishVariant variant, int count)
    {
        this.data = data;
        this.variant = variant;
        this.count = count;
    }
}
