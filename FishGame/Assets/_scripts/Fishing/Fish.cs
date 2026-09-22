using UnityEngine;

public enum FishVariant { Normal, Rare }
public class Fish
{


    public FishData data;
    public FishVariant variant;
    public int count;

    public Fish(FishData data, FishVariant variant, int count)
    {
        this.data = data;
        this.variant = variant;
        this.count = count;
    }
}
