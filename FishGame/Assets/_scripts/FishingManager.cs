using UnityEngine;

public class FishingManager : MonoBehaviour
{
    private IInputSource inputSource;

    public FishData[] fish;
    public int fishChance;

    public GameObject quickTimeUI;

    bool isFishing;
    private void Awake()
    {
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
}
