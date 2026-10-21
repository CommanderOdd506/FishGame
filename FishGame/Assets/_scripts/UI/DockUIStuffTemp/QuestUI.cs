
using UnityEngine;

public class QuestsUI : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID = ScreenID.Quests;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject questsPanel;



    public void OnShow()
    {
        questsPanel.SetActive(true);
    }

    public void OnHide()
    {
        questsPanel.SetActive(false);
    }
}
