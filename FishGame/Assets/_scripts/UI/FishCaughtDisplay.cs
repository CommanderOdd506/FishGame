using UnityEngine;
using UnityEngine.UI;

public class FishCaughtDisplay : MonoBehaviour
{
    public float popupTime = 3;
    public Image fishImage;
    public GameObject popupPanel;

    private float displayTimer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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

    private void FishCaught(FishData data)
    {
        popupPanel.SetActive(true);
        fishImage.sprite = data.image;
        displayTimer = popupTime;
    }

    private void OnDisable()
    {
        FishingManager.instance.FishCaught -= FishCaught;
    }
}
