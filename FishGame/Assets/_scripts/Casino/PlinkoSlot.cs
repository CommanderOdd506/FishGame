using UnityEngine;

public enum PlinkoRewardType { Multiplier, Nothing, CasinoFish }

// Put this on each trigger collider at the bottom of the board.
[RequireComponent(typeof(Collider))]
public class PlinkoSlot : MonoBehaviour
{
    public PlinkoRewardType rewardType = PlinkoRewardType.Multiplier;

    // Only used when rewardType is Multiplier. 0.5 = half the fish price back, 2 = double.
    public float multiplier = 2f;

    void OnTriggerEnter(Collider other)
    {
        PlinkoDropper dropper = other.GetComponentInParent<PlinkoDropper>();
        if (dropper != null)
        {
            dropper.ReportSlot(this);
        }
    }
}
