using UnityEngine;

public class UIInputHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public MonoBehaviour inputObject;
    private IInputSource inputSource;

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
            UIManager.Instance.ShowScreen(ScreenID.Inventory);
        }
    }
}
