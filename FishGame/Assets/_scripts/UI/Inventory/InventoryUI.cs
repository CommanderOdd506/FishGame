using UnityEngine;

public class InventoryUI : MonoBehaviour,IScreen
{
    [SerializeField] private ScreenID screenID;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject inventoryPanel;

    bool panelActive;


    //interface 

    public void OnShow()
    {
        panelActive = true;
        inventoryPanel.SetActive(panelActive);
    }

    public void OnHide()
    {
        panelActive = false;
        inventoryPanel.SetActive(panelActive);
    }
}
