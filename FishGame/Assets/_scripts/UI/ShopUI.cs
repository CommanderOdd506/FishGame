using UnityEngine;

public class ShopUI : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject shopPanel;

    bool panelActive;

    public void ToggleShopPanel()
    {
        panelActive = !panelActive;
        shopPanel.SetActive(panelActive);
    }

    //interface

    public void OnShow()
    {
        panelActive = true;
        shopPanel.SetActive(panelActive);
    }

    public void OnHide()
    {
        panelActive = false;
        shopPanel.SetActive(panelActive);
    }
}
