using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class QuestDisplayPanel : MonoBehaviour
{
    public TextMeshProUGUI reputationText;
    public TextMeshProUGUI coinText;
    public int QuestPanelNum;

    public GameObject fishImagePrefab;
    public RectTransform imageRoot;

    public Transform questPanelUIRoot;

    public GameObject DropPanelPrefab;
    public Transform dropPanelSpawn;

    private Quest currentQuest;

    public bool afterInitialization;
    List<GameObject> fishList = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (QuestPanelNum == 1)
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
        if (QuestManager.instance.TryTurnInQuest(QuestPanelNum))
        {

        }
    }

    private void OnDestroy()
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
        if (quest == null) return;

        if (quest != currentQuest && afterInitialization)
        {
            GameObject dropPanel = Instantiate(DropPanelPrefab, dropPanelSpawn);
            dropPanel.transform.SetParent(questPanelUIRoot, true);
            QuestDropDisplayPanel dropDisplayPanel = dropPanel.GetComponent<QuestDropDisplayPanel>();
            dropDisplayPanel.UpdatePanel(currentQuest);

            AudioManager.instance.PlayOneShot(4);
        }
        afterInitialization = true;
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
        currentQuest = quest;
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
