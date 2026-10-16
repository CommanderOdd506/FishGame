using TMPro;
using UnityEngine;

public class LicenseSelectorUI : MonoBehaviour
{
    public LicenseType licenseType;
    public TextMeshProUGUI nameText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void DrawLicense(int licenseInt)
    {
        licenseType = (LicenseType)licenseInt;

        switch (licenseInt)
        {
            case 0:
                nameText.text = "Starter License";
                break;
            case 1:
                nameText.text = "Basic License";
                break;
            case 2:
                nameText.text = "Intermediate License";
                break;
            case 3:
                nameText.text = "Expert License";
                break;
            default:
                nameText.text = "Starter License";
                break;
        }
    }
}
