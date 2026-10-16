using UnityEngine;

public class BuoyBarrier : MonoBehaviour
{
    public LicenseType licenseType;
    [SerializeField] private GameObject barrierVisual; // child with mesh + collider

    private void Start()
    {
        LicenseManager.instance.LicenseUpdated += CheckRegionUnlock;
        CheckRegionUnlock((int)LicenseManager.instance.CurrentLicense); // sync in case Load already ran
    }

    private void OnDestroy()
    {
        if (LicenseManager.instance != null)
            LicenseManager.instance.LicenseUpdated -= CheckRegionUnlock;
    }

    private void CheckRegionUnlock(int licenseInt)
    {
        barrierVisual.SetActive(licenseInt < (int)licenseType);
    }
}