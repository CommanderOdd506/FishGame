using UnityEngine;
using UnityEngine.UI;
public class BossPopupUI : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject bossPopupPanel;
    [SerializeField] private Button enterButton;
    [SerializeField] private int enterCost;
    [SerializeField] private BossFightDirector bossFightDirector;
    bool panelActive;

    public void ToggleBossPopupPanel()
    {
        panelActive = !panelActive;
        bossPopupPanel.SetActive(panelActive);
    }

    void Start()
    {
        PlayerWallet.instance.CoinsChanged += RefreshButtonInteractable;
    }

    void Update()
    {

    }

    public void RefreshButtonInteractable(int currentAmount)
    {
        if (currentAmount >= enterCost)
        {
            enterButton.interactable = true;

        }
        else
        {
            enterButton.interactable = false;
        }
    }

    public void ButtonPressed()
    {
        if (PlayerWallet.instance.TrySpend(enterCost))
        {
            bossFightDirector.StartBossSequence();
            UIManager.Instance.CloseAllScreens();
        }
    }

    //interface

    public void OnShow()
    {
        panelActive = true;
        bossPopupPanel.SetActive(panelActive);
    }

    public void OnHide()
    {
        panelActive = false;
        bossPopupPanel.SetActive(panelActive);
    }
}
