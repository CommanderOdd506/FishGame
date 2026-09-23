using UnityEngine;

public class FishingStartUIButton : MonoBehaviour
{

    public GameObject fishingButton;

    private void Start()
    {
        MakeInvisible();
        FishingManager.instance.EnteredHotspot += MakeVisible;
        FishingManager.instance.LeftHotspot += MakeInvisible;
    }

    private void OnDisable()
    {
        FishingManager.instance.EnteredHotspot -= MakeVisible;
        FishingManager.instance.LeftHotspot -= MakeInvisible;
    }

    public void MakeVisible()
    {
        fishingButton.SetActive(true);
    }

    public void MakeInvisible()
    {
        fishingButton.SetActive(false);
    }
    public void ButtonPressed()
    {
        FishingManager.instance.StartFishing();
    }
}
