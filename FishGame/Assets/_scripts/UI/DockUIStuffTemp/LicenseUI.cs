
using TMPro;
using UnityEngine;

public class LicenseUI : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID = ScreenID.Licenses;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject licensePanel;

    [SerializeField] private LicenseSelectorUI currentLicense;
    [SerializeField] private LicenseSelectorUI nextLicense;

    [SerializeField] private TextMeshProUGUI unlockText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private TextMeshProUGUI reputationText;
    [SerializeField] private GameObject inspectUI;

    public void Start()
    {
        RefreshScreen((int)LicenseManager.instance.CurrentLicense);
        LicenseManager.instance.LicenseUpdated += RefreshScreen;
    }

    public void OnDestroy()
    {
        LicenseManager.instance.LicenseUpdated -= RefreshScreen;
    }

    public void RefreshScreen(int licenseInt)
    {
        currentLicense.DrawLicense(licenseInt);

        //has expert license
        if (licenseInt >= 3)
        {
            nextLicense.gameObject.SetActive(false);
            inspectUI.gameObject.SetActive(false);
            costText.gameObject.SetActive(false);
            reputationText.gameObject.SetActive(false);
        }
        else // every other license
        {
            nextLicense.gameObject.SetActive(true);
            nextLicense.DrawLicense(licenseInt + 1);
            inspectUI.gameObject.SetActive(true);
            costText.gameObject.SetActive(true);
            reputationText.gameObject.SetActive(true);
        }
        unlockText.text = "Unlock " + LicenseManager.instance.GetNameByLicense(nextLicense.licenseType) + "?";
        costText.text = LicenseManager.instance.GetLicenseUnlockCost(nextLicense.licenseType).ToString();
        reputationText.text = LicenseManager.instance.GetLicenseRepUnlockCost(nextLicense.licenseType).ToString();
    }

    public void UnlockLicenseButton()
    {
        if ((int)currentLicense.licenseType < 3)
        {
            LicenseManager.instance.TryUnlockLicense(nextLicense.licenseType);
        }
    }

    public void OnShow()
    {
        licensePanel.SetActive(true);
    }

    public void OnHide()
    {
        licensePanel.SetActive(false);
    }
}
