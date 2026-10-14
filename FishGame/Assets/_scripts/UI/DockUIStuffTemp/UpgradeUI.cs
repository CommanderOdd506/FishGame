
using UnityEngine;

public class UpgradeUI : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID = ScreenID.Upgrades;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject upgradePanel;

    public void OnShow()
    {
        upgradePanel.SetActive(true);
    }

    public void OnHide()
    {
        upgradePanel.SetActive(false);
    }
}
