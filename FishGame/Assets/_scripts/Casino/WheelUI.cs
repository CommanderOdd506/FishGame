using UnityEngine;
using UnityEngine.UI;

// Spin-the-wheel version of the casino. All shared stuff lives in CasinoGameUI.
public class WheelUI : CasinoGameUI
{
    [Header("Wheel")]
    public SpinWheel wheel;

    [Header("Selected Fish Image (static)")]
    public Image fishImage;
    public Material starFoilMat;
    [Header("Sound")]
    public int spinSoundIndex = -1;
    public override void OnShow()
    {
        wheel.SpinFinished -= OnSpinFinished; // stops a double subscribe if OnShow runs twice
        wheel.SpinFinished += OnSpinFinished;
        base.OnShow();
    }

    public override void OnHide()
    {
        wheel.SpinFinished -= OnSpinFinished;
        base.OnHide();
    }

    protected override void ShowSelectedFish(Fish fish)
    {
        if (fishImage == null) return;

        fishImage.sprite = fish.data.image;

        bool isStar = fish.variant == FishVariant.Star;
        fishImage.material = isStar ? starFoilMat : null;

        StarFoilEffect foil = fishImage.GetComponent<StarFoilEffect>();
        if (foil != null) foil.enabled = isStar;

        fishImage.gameObject.SetActive(true);
    }

    protected override void StartGame()
    {
        wheel.Spin();

        if (spinSoundIndex >= 0 && AudioManager.instance != null)
            AudioManager.instance.PlayOneShot(spinSoundIndex);
    }

    protected override void ClearGame()
    {
        // The wheel stays where it landed. Only the fish image goes away.
        if (fishImage != null) fishImage.gameObject.SetActive(false);
    }

    void OnSpinFinished(CasinoReward reward)
    {
        // Fish stays visible for the whole spin, then disappears with the result
        if (fishImage != null) fishImage.gameObject.SetActive(false);

        FinishRound(reward.rewardType, reward.multiplier);
    }
}