using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class QuestDisplayPanel : MonoBehaviour
{
    public TextMeshProUGUI reputationText;
    public TextMeshProUGUI coinText;
    public int QuestPanelNum;

    public GameObject fishImagePrefab;
    public RectTransform imageRoot;


    List<GameObject> fishList = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (QuestPanelNum  == 1)
        {
            QuestManager.instance.OnQuest1Updated += UpdatePanel;
        }
        
        if (QuestPanelNum == 2)
        {
            QuestManager.instance.OnQuest2Updated += UpdatePanel;
        }

        if (QuestPanelNum == 1)
        {
            UpdatePanel(QuestManager.instance.Quest1);
        }
        else if (QuestPanelNum == 2)
        {
            UpdatePanel(QuestManager.instance.Quest2);
        }
    }

    public void PressCompletionButton()
    {
        QuestManager.instance.TryTurnInQuest(QuestPanelNum);
    }

    private void OnDisable()
    {
        if (QuestPanelNum == 1)
        {
            QuestManager.instance.OnQuest1Updated -= UpdatePanel;
        }
        else if (QuestPanelNum == 2)
        {
            QuestManager.instance.OnQuest2Updated -= UpdatePanel;
        }

    }

    void UpdatePanel(Quest quest)
    {
        reputationText.text = quest.reputationReward.ToString();
        coinText.text = quest.coinReward.ToString();
        ClearFishObjects();
        foreach (FishData fish  in quest.requiredFish)  
        {
            GameObject newFish = Instantiate(fishImagePrefab, imageRoot);
            Image imageComponent = newFish.GetComponent<Image>();
            if(imageComponent != null)
            {
                imageComponent.sprite = fish.image;
            }
            fishList.Add(newFish);
        }
    }

    void ClearFishObjects()
    {
        foreach(GameObject obj in fishList)
        {
            Destroy(obj);
        }
        fishList.Clear();
    }
}
