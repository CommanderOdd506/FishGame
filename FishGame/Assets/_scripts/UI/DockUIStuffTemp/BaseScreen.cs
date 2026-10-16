using UnityEngine;

public class BaseScreen : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID = ScreenID.Licenses;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject screenPanel;

    public void OnShow()
    {
        screenPanel.SetActive(true);
    }

    public void OnHide()
    {
        screenPanel.SetActive(false);
    }
}
