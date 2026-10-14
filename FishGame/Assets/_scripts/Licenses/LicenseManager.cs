using UnityEngine;

public enum LicenseType { Starter = 0, Basic = 0, Intermediate = 0, Expert = 0 }
public class LicenseManager : MonoBehaviour
{
    private LicenseType currentLicense;

    public LicenseType CurrentLicense => currentLicense;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
