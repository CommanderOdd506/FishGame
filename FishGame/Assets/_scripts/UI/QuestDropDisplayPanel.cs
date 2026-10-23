using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class QuestDropDisplayPanel : MonoBehaviour
{
    public TextMeshProUGUI reputationText;
    public TextMeshProUGUI coinText;

    public GameObject fishImagePrefab;
    public RectTransform imageRoot;


    public float startSpeed = 5;
    public float acceleration = 5;
    float currentSpeed;
    List<GameObject> fishList = new List<GameObject>();

    public float maxSpinSpeed = 30;
    public float spinDelay = 0.2f;
    float spinSpeed;
    float timeAlive;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void OnEnable()
    {
        currentSpeed = startSpeed;
        spinSpeed = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        timeAlive = 0;
        Invoke("DestroyObject", 2);
    }

    void DestroyObject()
    {
        Destroy(gameObject);
    }
    public void UpdatePanel(Quest quest)
    {
        reputationText.text = quest.reputationReward.ToString();
        coinText.text = quest.coinReward.ToString();
        ClearFishObjects();
        foreach (FishData fish in quest.requiredFish)
        {
            GameObject newFish = Instantiate(fishImagePrefab, imageRoot);
            QuestFishUI imageComponent = newFish.GetComponent<QuestFishUI>();
            if (imageComponent != null)
            {
                imageComponent.fishImage.sprite = fish.image;
            }
            fishList.Add(newFish);
        }
    }

    private void Update()
    {

        currentSpeed += acceleration * Time.deltaTime;
        transform.localPosition += Vector3.down * currentSpeed * Time.deltaTime;

        timeAlive += Time.deltaTime;
        if (timeAlive > spinDelay)
        {
            transform.Rotate(0, 0, spinSpeed * Time.deltaTime);
        }
    }
    void ClearFishObjects()
    {
        foreach (GameObject obj in fishList)
        {
            Destroy(obj);
        }
        fishList.Clear();
    }
}
