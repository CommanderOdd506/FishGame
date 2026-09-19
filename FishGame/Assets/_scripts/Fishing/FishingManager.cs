using UnityEngine;

public class FishingManager : MonoBehaviour
{
    public static FishingManager instance;

    public MonoBehaviour mingameObject;

    private IInputSource inputSource;

    public FishData[] fish;
    public int fishChance;

    public GameObject quickTimeUI;
    public IFishingMinigame minigame;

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
        inputSource = GetComponent<IInputSource>();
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
    void StartFishing()
    {
        if (!isFishing)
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
        }
        else
        {
            Debug.Log("Fail");
        }
        StopFishing();
        minigame.Finished -= HandleMinigameCompletion;
    }
    public void SetHotspot(bool playerCollided)
    {
        canFish = playerCollided;
        if (!playerCollided)
        {
            StopFishing();
            minigame.Abort();
        }
    }
}
