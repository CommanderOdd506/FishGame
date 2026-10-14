using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class AugmentTreeNode : MonoBehaviour
{
    public TextMeshProUGUI augmentNameText;
    public TextMeshProUGUI upgradeNameText;

    public TextMeshProUGUI coinsText;
    AugmentData data;
    Upgrade upgrade;
    int level = 0;
    int cost = 0;

    bool isUpgrade = false;
    public Button button;
    public void InitializeNode(AugmentData data, Upgrade upgrade = null, int level = 0, int cost = 10)
    {
        this.data = data;
        this.upgrade = upgrade;
        this.level = level;
        this.cost = cost;
        isUpgrade = upgrade != null;

        augmentNameText.text = isUpgrade ? "" : data.name;
        upgradeNameText.text = isUpgrade && level == 0 ? upgrade.statName : "";
        coinsText.text = cost.ToString();
    }

    public void OnNodeClicked()
    {
        if (isUpgrade)
        {
            AugmentManager.Instance.TryUpgradeAugment(data, upgrade.key, level);
        }
        else
        {
            AugmentManager.Instance.TryUnlockAugment(data);
        }
    }

    public void Refresh(int unlockedCount = 0, bool augmentUnlocked = true)
    {
        if (!isUpgrade)
        {
            button.interactable = !augmentUnlocked;

            return;
        }

        bool isOwned = level < unlockedCount;
        bool isBuyable = augmentUnlocked && level == unlockedCount;

        button.interactable = isBuyable;
    }
}
