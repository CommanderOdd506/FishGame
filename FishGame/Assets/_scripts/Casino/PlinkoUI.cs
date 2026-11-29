using UnityEngine;
using UnityEngine.UI;

// Plinko version of the casino. All shared stuff lives in CasinoGameUI.
public class PlinkoUI : CasinoGameUI
{
    [Header("Plinko")]
    public PlinkoDropper dropper;
    public float stuckTimeout = 8f;

    [Header("Selected Fish Image (static)")]
    public Image fishImage;
    public Material starFoilMat;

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
        ShowStaticFishImage(fish);
    }

    protected override void StartGame()
    {
        dropTimer = 0f;
        dropper.Drop();
    }

    protected override void ClearGame()
    {
        dropper.Hide();
        HideStaticFishImage();
    }

    void OnLandedInSlot(PlinkoSlot slot)
    {
        // Fish image stays up for the whole drop, then disappears with the result
        HideStaticFishImage();
        FinishRound(slot.rewardType, slot.multiplier);
    }

    void ShowStaticFishImage(Fish fish)
    {
        if (fishImage == null) return;

        fishImage.sprite = fish.data.image;

        bool isStar = fish.variant == FishVariant.Star;
        fishImage.material = isStar ? starFoilMat : null;

        StarFoilEffect foil = fishImage.GetComponent<StarFoilEffect>();
        if (foil != null) foil.enabled = isStar;

        fishImage.gameObject.SetActive(true);
    }

    void HideStaticFishImage()
    {
        if (fishImage != null) fishImage.gameObject.SetActive(false);
    }
}