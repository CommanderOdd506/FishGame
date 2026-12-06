using UnityEngine;
using UnityEngine.UI;
public class CertificatePopupUI : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject certificatePopupPanel;
    [SerializeField] private Button enterButton;
    [SerializeField] private int enterCost;
    bool panelActive;

    public void ToggleBossPopupPanel()
    {
        panelActive = !panelActive;
        certificatePopupPanel.SetActive(panelActive);
    }


    void Update()
    {

    }

    public void ResetGame()
    {
        SaveSystem.instance.ResetGame();
    }
    public void ButtonPressed()
    {
        if (PlayerWallet.instance.TrySpend(enterCost))
        {
            UIManager.Instance.CloseAllScreens();
        }
    }

    //interface

    public void OnShow()
    {
        panelActive = true;
        certificatePopupPanel.SetActive(panelActive);
    }

    public void OnHide()
    {
        panelActive = false;
        certificatePopupPanel.SetActive(panelActive);
    }
}
