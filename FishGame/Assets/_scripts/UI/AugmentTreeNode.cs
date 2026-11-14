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

    // ADDED: the node's background Image, swapped to the augment's root art on the base node
    public Image nodeImage;

    // ADDED: upgrade node colors - bought, next one you can buy, and ones not reachable yet
    public Color unlockedUpgradeColor = Color.green;
    public Color availableUpgradeColor = Color.white;
    public Color lockedUpgradeColor = Color.red;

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


        // ADDED: give the base node its own art so it stands out from the upgrade branches
        if (!isUpgrade && nodeImage != null && data.rootNodeSprite != null)
        {
            nodeImage.sprite = data.rootNodeSprite;
        }

        Refresh();
    }
    void OnEnable()
    {
        if (data != null) Refresh();   // re-check every time the shop opens
    }

    // CHANGED: first click inspects, clicking the same node again while it's inspected buys it
    public void OnNodeClicked()
    {
        AugmentInspectPanel inspectPanel = AugmentInspectPanel.Instance;

        if (inspectPanel.IsInspecting(data, upgrade, level))
        {
            inspectPanel.OnBuyClicked();
        }
        else
        {
            inspectPanel.Inspect(data, upgrade, level);
        }
    }

    public void Refresh(int unlockedCount = 0, bool augmentUnlocked = true)
    {
        Refresh();
    }

    public void Refresh()
    {
        bool augmentUnlocked = AugmentManager.Instance.IsAugmentUnlocked(data);

        // root node: clickable until the augment is bought
        if (!isUpgrade)
        {
            button.interactable = !augmentUnlocked;
            return;
        }

        // upgrade node: only the next level in the line is clickable
        int unlockedCount = AugmentManager.Instance.GetUnlockedLevel(data, upgrade.key);
        button.interactable = augmentUnlocked && level == unlockedCount;

        // ADDED: green = bought, white = next one you can buy, red = not reachable yet
        bool isOwned = level < unlockedCount;
        SetUpgradeColor(isOwned, button.interactable);
    }

    void SetUpgradeColor(bool isOwned, bool isAvailable)
    {
        if (nodeImage == null) return;

        // the Button's disabled tint still applies on top, so green and red nodes stay dimmed like before
        if (isOwned) nodeImage.color = unlockedUpgradeColor;
        else if (isAvailable) nodeImage.color = availableUpgradeColor;
        else nodeImage.color = lockedUpgradeColor;
    }
}