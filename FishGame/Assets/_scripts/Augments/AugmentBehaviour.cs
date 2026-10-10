using UnityEngine;

public class AugmentBehaviour : MonoBehaviour
{
    public AugmentData data;
    public bool isUnlocked;
    public virtual void Unlock() { }

    public virtual void UnlockUpgrade(StatKey key, int level)
    {

    }

}
