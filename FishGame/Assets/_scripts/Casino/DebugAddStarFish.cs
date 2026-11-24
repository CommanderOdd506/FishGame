using System.Collections;
using UnityEngine;

// TESTING ONLY: drop this on any active object in the scene.
// Adds Star variant fish to the inventory shortly after Play starts.
public class DebugAddStarFish : MonoBehaviour
{
    public FishData[] starFishToAdd;
    public int amountOfEach = 2;

    // Waits a moment so the save system's load doesn't overwrite the test fish
    public float delayBeforeAdding = 0.5f;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(delayBeforeAdding);
        AddStarFish();
    }

    // Right-click the component header in Play mode to add more any time
    [ContextMenu("Add Star Fish Now")]
    void AddStarFish()
    {
        if (FishingManager.instance == null)
        {
            Debug.LogWarning("DebugAddStarFish: no FishingManager in the scene");
            return;
        }

        foreach (FishData fishData in starFishToAdd)
        {
            if (fishData == null) continue;

            bool wasAdded = FishingManager.instance.inventory.TryAddFish(fishData, FishVariant.Star, amountOfEach);
            Debug.Log("DebugAddStarFish: " + fishData.name + " x" + amountOfEach + " added = " + wasAdded);
        }
    }
}
