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
}
