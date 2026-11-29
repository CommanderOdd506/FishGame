using UnityEngine;

// Plinko version of the casino. All shared stuff lives in CasinoGameUI.
public class PlinkoUI : CasinoGameUI
{
    [Header("Plinko")]
    public PlinkoDropper dropper;
    public float stuckTimeout = 8f;

    private float dropTimer;

    public override void OnShow()
    {
        dropper.LandedInSlot -= OnLandedInSlot; // stops a double subscribe if OnShow runs twice
        dropper.LandedInSlot += OnLandedInSlot;
        base.OnShow();
    }

    public override void OnHide()
    {
        dropper.LandedInSlot -= OnLandedInSlot;
        base.OnHide();
    }

    void Update()
    {
        if (state != CasinoState.Playing) return;

        dropTimer += Time.deltaTime;
        if (dropTimer >= stuckTimeout)
        {
            dropper.Nudge();
            dropTimer = 0f;
        }
    }

    protected override void ShowSelectedFish(Fish fish)
    {
        dropper.ShowFish(fish);
    }

    protected override void StartGame()
    {
        dropTimer = 0f;
        dropper.Drop();
    }

    protected override void ClearGame()
    {
        dropper.Hide();
    }

    void OnLandedInSlot(PlinkoSlot slot)
    {
        FinishRound(slot.rewardType, slot.multiplier);
    }
}