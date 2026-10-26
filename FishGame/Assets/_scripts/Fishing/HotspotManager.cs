using System.Collections.Generic;
using UnityEngine;
public class HotspotManager : MonoBehaviour
{
    public static HotspotManager instance;

    private List<FishingHotspot> fishingHotspots;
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

    // Update is called once per frame
    void Update()
    {

    }
}
