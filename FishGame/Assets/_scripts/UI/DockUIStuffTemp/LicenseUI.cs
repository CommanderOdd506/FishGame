
using UnityEngine;

public class LicenseUI : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID = ScreenID.Licenses;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject licensePanel;

    public void OnShow()
    {
        licensePanel.SetActive(true);
    }

    public void OnHide()
    {
        licensePanel.SetActive(false);
    }
}
