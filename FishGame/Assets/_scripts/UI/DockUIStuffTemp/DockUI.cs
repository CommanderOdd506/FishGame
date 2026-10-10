
using UnityEngine;

public class DockUI : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID = ScreenID.Dock;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject dockPanel;

    public void OpenDock()
    {
        UIManager.Instance.ShowScreen(ScreenID.Dock);
    }

    public void OpenShop()
    {
        UIManager.Instance.ShowScreen(ScreenID.Shop);
    }

    public void OpenUpgrades()
    {
        UIManager.Instance.ShowScreen(ScreenID.Upgrades);
    }

    public void OpenLicenses()
    {
        UIManager.Instance.ShowScreen(ScreenID.Licenses);
    }

    public void OpenQuests()
    {
        UIManager.Instance.ShowScreen(ScreenID.Quests);
    }

public void OnShow()
{
    Debug.Log("DockUI.OnShow called");

    if (dockPanel != null)
        dockPanel.SetActive(true);
    else
        Debug.LogWarning("DockUI: Dock Panel is not assigned");
}

public void OnHide()
{
    if (dockPanel != null)
        dockPanel.SetActive(false);
}

}
