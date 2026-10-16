using System;
using UnityEngine;
public enum LicenseType { Starter = 0, Basic = 1, Intermediate = 2, Expert = 3 }
public class LicenseManager : MonoBehaviour, ISaveable
{
    public static LicenseManager instance;
    private LicenseType currentLicense = LicenseType.Starter;

    public int basicAmount = 100;
    public int intermediateAmount = 500;
    public int expertAmount = 1000;
    public LicenseType CurrentLicense => currentLicense;
    public event Action<int> LicenseUpdated;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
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

    public int GetLicenseUnlockCost(LicenseType type)
    {
        switch (type)
        {
            case LicenseType.Basic:
                return basicAmount;
                break;
            case LicenseType.Intermediate:
                return intermediateAmount;
                break;
            case LicenseType.Expert:
                return expertAmount;
                break;
            default:
                return basicAmount;
                break;
        }
    }

    public string GetNameByLicense(LicenseType type)
    {
        switch (type)
        {
            case LicenseType.Starter:
                return "Starter License";
                break;
            case LicenseType.Basic:
                return "Basic License";
                break;
            case LicenseType.Intermediate:
                return "Intermediate License";
                break;
            case LicenseType.Expert:
                return "Expert License";
                break;
            default:
                return "Starter License";
                break;
        }
    }

    public bool TryUnlockLicense(LicenseType licenseType)
    {
        if (currentLicense == licenseType) return false;

        //basic
        if ((int)licenseType == 1 && (int)currentLicense < (int)licenseType && PlayerWallet.instance.TrySpend(basicAmount))
        {
            UnlockLicense(1);
        }

        //intermediate
        if ((int)licenseType == 2 && (int)currentLicense < (int)licenseType && PlayerWallet.instance.TrySpend(intermediateAmount))
        {
            UnlockLicense(2);
        }

        //expert
        if ((int)licenseType == 3 && (int)currentLicense < (int)licenseType && PlayerWallet.instance.TrySpend(expertAmount))
        {
            UnlockLicense(3);
        }

        return false;
    }

    private void UnlockLicense(int licenseInt)
    {
        currentLicense = (LicenseType)licenseInt;
        LicenseUpdated?.Invoke((int)currentLicense);
    }


    public void Save(SaveData saveData)
    {
        saveData.licenseId = (int)currentLicense;
    }


    public void Load(SaveData saveData)
    {
        for (int i = 0; i <= saveData.licenseId; i++)
        {
            UnlockLicense(i);
            LicenseUpdated?.Invoke(i);
        }
    }
}
