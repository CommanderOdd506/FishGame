using UnityEngine;
using UnityEngine.UI;

public class FishCaughtDisplay : MonoBehaviour
{
    public float popupTime = 3;
    public Image fishImage;
    public GameObject popupPanel;
    public Material starFoilMat;
    public GameObject starIcon;

    private float displayTimer;
    private StarFoilEffect foil;

    void Start()
    {
        foil = fishImage.GetComponent<StarFoilEffect>();
        FishingManager.instance.FishCaught += FishCaught;
        popupPanel.SetActive(false);
    }

    private void Update()
    {
        if (displayTimer > 0)
        {
            displayTimer -= Time.deltaTime;
        }
        else
        {
            displayTimer = 0;
            popupPanel.SetActive(false);
        }
    }

    private void FishCaught(FishData data, FishVariant variant)
    {
        popupPanel.SetActive(true);
        fishImage.sprite = data.image;

        bool isStar = variant == FishVariant.Star;
        fishImage.material = isStar ? starFoilMat : null;
        if (foil != null) foil.enabled = isStar;
        if (starIcon != null) starIcon.SetActive(isStar);

        displayTimer = popupTime;
    }

    private void OnDestroy()
    {
        if (FishingManager.instance != null)
            FishingManager.instance.FishCaught -= FishCaught;
    }
}