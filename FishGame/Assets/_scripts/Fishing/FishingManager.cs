using UnityEngine;
using System;
public class FishingManager : MonoBehaviour
{
    public static FishingManager instance;

    [Header("Inventory")]
    public FishInventory inventory;

    public MonoBehaviour inputObject;
    private IInputSource inputSource;

    [Header("Minigame")]
    public MonoBehaviour mingameObject;
    public GameObject quickTimeUI;
    public IFishingMinigame minigame;

    //Events
    public event Action EnteredHotspot;
    public event Action LeftHotspot;

    FishingHotspot currentHotspot;

    bool isFishing;
    bool canFish;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        inputSource = (IInputSource)inputObject;
        minigame = (IFishingMinigame)mingameObject;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        InputState input = inputSource.ReadInput();
        if (canFish && !isFishing && input.StartFishing)
        {
            StartFishing();
        }
    }

    void StopFishing()
    {
        if (isFishing)
        {
            isFishing = false;
        }

    }
    public void StartFishing()
    {
        if (!isFishing && canFish)
        {
            isFishing = true;
            minigame.StartMinigame();
            minigame.Finished += HandleMinigameCompletion;

        }
    }

    public void HandleMinigameCompletion(bool conclusion)
    {

        if (conclusion)
        {
            Debug.Log("Success");
            inventory.TryAddFish(currentHotspot.fish[UnityEngine.Random.Range(0, currentHotspot.fish.Length - 1)], FishVariant.Normal, 1);
        }
        else
        {
            Debug.Log("Fail");
        }
        StopFishing();
        minigame.Finished -= HandleMinigameCompletion;
    }
    public void SetHotspot(bool playerCollided, FishingHotspot hotspot)
    {
        canFish = playerCollided;
        // left
        if (!playerCollided)
        {
            LeftHotspot?.Invoke();
            StopFishing();
            minigame.Abort();
            currentHotspot = null;
        }
        else // entered
        {
            EnteredHotspot?.Invoke();
            currentHotspot = hotspot;
        }
    }
}
