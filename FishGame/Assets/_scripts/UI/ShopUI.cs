using UnityEngine;

public class ShopUI : MonoBehaviour
{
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
}
