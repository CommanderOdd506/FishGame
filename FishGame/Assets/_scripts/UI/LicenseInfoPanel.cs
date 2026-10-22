using UnityEngine;
using UnityEngine.UI;
public class LicenseInfoPanel : MonoBehaviour
{
    public Image licenseImage;

    public LicenseType licenseType;
    //public TextMeshProUGUI nameText;

    public Sprite[] sprites;
    void Start()
    {
        LicenseManager.instance.LicenseUpdated += DrawLicense;
    }

    private void OnDestroy()
    {
        LicenseManager.instance.LicenseUpdated -= DrawLicense;
    }

    public void DrawLicense(int licenseInt)
    {
        licenseType = (LicenseType)licenseInt;

        switch (licenseInt)
        {
            case 0:
                //nameText.text = "Starter License";
                licenseImage.sprite = sprites[0];
                break;
            case 1:
                //nameText.text = "Basic License";
                licenseImage.sprite = sprites[1];
                break;
            case 2:
                //nameText.text = "Intermediate License";
                licenseImage.sprite = sprites[2];
                break;
            case 3:
                //nameText.text = "Expert License";
                licenseImage.sprite = sprites[3];
                break;
            default:
                //nameText.text = "Starter License";
                licenseImage.sprite = sprites[4];
                break;
        }
    }
}
