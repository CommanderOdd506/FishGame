using UnityEngine;
public class CertificatePopupUI : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject certificatePopupPanel;
    bool panelActive;

    public void ToggleCertificatePopupPanel()
    {
        panelActive = !panelActive;
        certificatePopupPanel.SetActive(panelActive);
    }

    void Start()
    {
        BeastiaryManager.instance.BeastiaryComplete += Instance_BeastiaryComplete; ;
    }

    private void Instance_BeastiaryComplete()
    {
        UIManager.Instance.ShowScreen(ScreenID);
    }

    void Update()
    {

    }

    public void ResetGame()
    {
        SaveSystem.instance.ResetGame();
        SceneLoader.Instance.ReturnToMainMenu();
    }
    public void ButtonPressed()
    {
        UIManager.Instance.CloseAllScreens();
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
