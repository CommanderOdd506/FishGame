using UnityEngine;

public class AugmentBehaviour : MonoBehaviour
{
    public AugmentData data;
    public bool isUnlocked;
    public virtual void Unlock() { }

    public Upgrade GetUpgradeFromKey(StatKey key)
    {
        foreach (var upgrade in data.upgrades)
        {
            if (upgrade.key == key)
            {
                return upgrade;
            }
        }
        return null;
    }

    public virtual void UnlockUpgrade(StatKey key, int level)
    {

    }

}
