using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class AugmentTreeNode : MonoBehaviour
{
    public TextMeshProUGUI augmentNameText;
    AugmentData data;
    Upgrade upgrade;
    int level = 0;

    bool isUpgrade = false;
    public Button button;
    public void InitializeNode(AugmentData data, Upgrade upgrade = null, int level = 0)
    {
        this.data = data;
        this.upgrade = upgrade;
        this.level = level;
        isUpgrade = upgrade != null;

        augmentNameText.text = isUpgrade ? upgrade.statName : data.name;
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

    public void Refresh(int unlockedCount, bool augmentUnlocked)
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
