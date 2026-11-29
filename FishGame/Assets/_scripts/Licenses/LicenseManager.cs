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
    public int unlockSoundIndex = 10;
    public int basicRepAmount = 20;
    public int intermediateRepAmount = 200;
    public int expertRepAmount = 500;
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
    public int GetLicenseRepUnlockCost(LicenseType type)
    {
        switch (type)
        {
            case LicenseType.Basic:
                return basicRepAmount;
                break;
            case LicenseType.Intermediate:
                return intermediateRepAmount;
                break;
            case LicenseType.Expert:
                return expertRepAmount;
                break;
            default:
                return basicRepAmount;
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
        if ((int)licenseType == 1 && (int)currentLicense < (int)licenseType && PlayerWallet.instance.CanAfford(basicAmount) && PlayerWallet.instance.CanAffordReputation(basicRepAmount))
        {
            UnlockLicense(1);
            PlayerWallet.instance.TrySpend(basicAmount);
            PlayUnlockSound();
            return true;
        }

        //intermediate
        if ((int)licenseType == 2 && (int)currentLicense < (int)licenseType && PlayerWallet.instance.CanAfford(intermediateAmount) && PlayerWallet.instance.CanAffordReputation(intermediateRepAmount))
        {
            PlayerWallet.instance.TrySpend(intermediateAmount);
            UnlockLicense(2);
            PlayUnlockSound();
            return true;
        }

        //expert
        if ((int)licenseType == 3 && (int)currentLicense < (int)licenseType && PlayerWallet.instance.CanAfford(expertAmount) && PlayerWallet.instance.CanAffordReputation(expertRepAmount))
        {
            PlayerWallet.instance.TrySpend(expertAmount);
            UnlockLicense(3);
            PlayUnlockSound();
            return true;
        }

        return false;
    }
    private void PlayUnlockSound()
    {
        if (unlockSoundIndex >= 0 && AudioManager.instance != null)
            AudioManager.instance.PlayOneShot(unlockSoundIndex);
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
