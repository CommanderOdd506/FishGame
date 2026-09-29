using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public MonoBehaviour inputObject;
    private IInputSource inputSource;

    [SerializeField] private GameObject inventoryPanel;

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

        if (input.OpenInventory)
        {
            ToggleInventoryPanel();
        }
    }

    public void ToggleInventoryPanel()
    {
        panelActive = !panelActive;
        inventoryPanel.SetActive(panelActive);
    }
}
