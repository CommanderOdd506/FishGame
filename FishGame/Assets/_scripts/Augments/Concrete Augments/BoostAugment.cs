using NUnit.Framework.Constraints;
using UnityEngine;

public class BoostAugment : AugmentBehaviour
{
    public GameObject boostButton;

    private void Start()
    {
        boostButton.SetActive(false);
    }
    public override void Unlock()
    {
        Debug.Log("Boost Unlocked");
        boostButton.SetActive(true);
    }

    public override void UnlockUpgrade(StatKey key)
    {
        switch(key)
        {
            case StatKey.BoostSpeed:
                break;
            case StatKey.BoostDuration:
                break;
            default:
                Debug.LogWarning(key.ToString() + " is not an available upgrade to " + data.name); 
                break;
        }
    }
}
