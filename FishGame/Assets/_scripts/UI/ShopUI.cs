using UnityEngine;

public class ShopUI : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID;
    public ScreenID ScreenID => screenID;
    public MonoBehaviour inputObject;
    private IInputSource inputSource;

    [SerializeField] private GameObject shopPanel;

    bool panelActive;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputSource = (IInputSource)inputObject;
    }

    // Update is called once per frame
    void Update()
    {
        InputState input = inputSource.ReadInput();
    }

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
