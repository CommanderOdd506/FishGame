using System;
using UnityEngine;
public enum LicenseType { Starter = 0, Basic = 1, Intermediate = 2, Expert = 3 }
public class LicenseManager : MonoBehaviour
{
    public static LicenseManager instance;
    private LicenseType currentLicense;

    public int basicAmount = 100;
    public int intermediateAmount = 500;
    public int expertAmount = 1000;
    public LicenseType CurrentLicense => currentLicense;
    public event Action<int> LicenseUpdated;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool TryUnlockLicense(LicenseType licenseType)
    {
        if (currentLicense == licenseType) return false;

        //basic
        if ((int)licenseType == 1 && (int)currentLicense < (int)licenseType && PlayerWallet.instance.CanAfford(basicAmount))
        {
            UnlockLicense(1);
        }

        //intermediate
        if ((int)licenseType == 2 && (int)currentLicense < (int)licenseType && PlayerWallet.instance.CanAfford(intermediateAmount))
        {
            UnlockLicense(2);
        }

        //expert
        if ((int)licenseType == 3 && (int)currentLicense < (int)licenseType && PlayerWallet.instance.CanAfford(expertAmount))
        {
            UnlockLicense(3);
        }

        return false;
    }

    private void UnlockLicense(int licenseInt)
    {
        LicenseUpdated?.Invoke(3);
    }
}
