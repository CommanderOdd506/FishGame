using UnityEngine;
public class BossRewardPopup : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject bossRewardPanel;
    bool panelActive;

    public void ToggleBossPopupPanel()
    {
        panelActive = !panelActive;
        bossRewardPanel.SetActive(panelActive);
    }


    void Update()
    {

    }


    //interface

    public void OnShow()
    {
        panelActive = true;
        bossRewardPanel.SetActive(panelActive);
    }

    public void OnHide()
    {
        panelActive = false;
        bossRewardPanel.SetActive(panelActive);
    }
}
