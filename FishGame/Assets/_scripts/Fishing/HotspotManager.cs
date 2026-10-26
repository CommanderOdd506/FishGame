using System.Collections.Generic;
using UnityEngine;
public class HotspotManager : MonoBehaviour
{
    public static HotspotManager instance;

    private List<FishingHotspot> fishingHotspots = new List<FishingHotspot>();

    // Read-only access for the radar augment
    public List<FishingHotspot> FishingHotspots => fishingHotspots;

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

        FishingHotspot[] fishingHotspotsArray = FindObjectsByType<FishingHotspot>();
        foreach (FishingHotspot hotspot in fishingHotspotsArray)
        {
            fishingHotspots.Add(hotspot);
            hotspot.RandomizeStart();
        }
    }

    private void OnDestroy()
    {
        fishingHotspots.Clear();
    }

    // The manager stays on, so it runs every hotspot's timer
    // (including the ones that are currently turned off)
    void Update()
    {
        foreach (FishingHotspot hotspot in fishingHotspots)
        {
            hotspot.TickTimer(Time.deltaTime);
        }
    }
}