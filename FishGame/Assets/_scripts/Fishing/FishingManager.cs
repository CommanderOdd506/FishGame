using UnityEngine;

public class FishingManager : MonoBehaviour
{
    public static FishingManager instance;
    private IInputSource inputSource;

    public FishData[] fish;
    public int fishChance;

    public GameObject quickTimeUI;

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
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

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
        }
    }

    public void SetHotspot(bool playerCollided)
    {
        canFish = playerCollided;
    }
}
