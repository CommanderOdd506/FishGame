using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Right-side panel in the mechanic menu. Clicking a node shows its info here,
// and the Buy button does the actual purchase.
public class AugmentInspectPanel : MonoBehaviour
{
    public static AugmentInspectPanel Instance;

    // keep this a CHILD of the object this script is on, so Start/events still run while it's hidden
    public GameObject panelRoot;

    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI costText;
    public Button buyButton;
    public TextMeshProUGUI buyButtonText;

    private AugmentData inspectedAugment;
    private Upgrade inspectedUpgrade; // null when inspecting the augment itself (root node)
    private int inspectedLevel;

    void Awake()
    {
        Instance = this;
        buyButton.onClick.AddListener(OnBuyClicked);
        Close();
    }

    void Start()
    {
        if (AugmentManager.Instance == null) return;
        AugmentManager.Instance.OnAugmentUnlocked += HandleAugmentUnlocked;
        AugmentManager.Instance.OnUpgradeUnlocked += HandleUpgradeUnlocked;
        AugmentManager.Instance.OnAugmentsReset += RefreshPanel;
    }

    void OnDestroy()
    {
        if (AugmentManager.Instance == null) return;
        AugmentManager.Instance.OnAugmentUnlocked -= HandleAugmentUnlocked;
        AugmentManager.Instance.OnUpgradeUnlocked -= HandleUpgradeUnlocked;
        AugmentManager.Instance.OnAugmentsReset -= RefreshPanel;
    }

    public void Inspect(AugmentData augment, Upgrade upgrade, int level)
    {
        inspectedAugment = augment;
        inspectedUpgrade = upgrade;
        inspectedLevel = level;

        panelRoot.SetActive(true);
        RefreshPanel();
    }

    // ADDED: true if this exact node is the one currently shown in the panel
    public bool IsInspecting(AugmentData augment, Upgrade upgrade, int level)
    {
        if (!panelRoot.activeSelf || inspectedAugment != augment || inspectedUpgrade != upgrade) return false;

        // the root node has no level, so only compare levels for upgrade nodes
        return upgrade == null || inspectedLevel == level;
    }

    public void Close()
    {
        inspectedAugment = null;
        inspectedUpgrade = null;
        panelRoot.SetActive(false);
    }

    void RefreshPanel()
    {
        if (inspectedAugment == null) return;

        bool augmentUnlocked = AugmentManager.Instance.IsAugmentUnlocked(inspectedAugment);

        // root node: buying the augment itself
        if (inspectedUpgrade == null)
        {
            titleText.text = inspectedAugment.name;
            descriptionText.text = inspectedAugment.description;
            levelText.text = "";
            costText.text = inspectedAugment.cost.ToString();

            if (augmentUnlocked) SetBuyState("Owned", false);
            else SetBuyState("Buy", true);
            return;
        }

        // upgrade node: buying one level of an upgrade
        int unlockedCount = AugmentManager.Instance.GetUnlockedLevel(inspectedAugment, inspectedUpgrade.key);
        int maxLevel = inspectedUpgrade.levelEntries.Length;
        LevelEntry levelEntry = inspectedUpgrade.levelEntries[inspectedLevel];

        titleText.text = inspectedUpgrade.statName;
        descriptionText.text = inspectedUpgrade.description;
        levelText.text = "Level " + (inspectedLevel + 1) + " / " + maxLevel;
        costText.text = levelEntry.cost.ToString();

        if (inspectedLevel < unlockedCount) SetBuyState("Owned", false);
        else if (!augmentUnlocked) SetBuyState("Unlock " + inspectedAugment.name + " first", false);
        else if (inspectedLevel > unlockedCount) SetBuyState("Buy previous level first", false);
        else SetBuyState("Buy", true);
    }

    void SetBuyState(string label, bool canBuy)
    {
        buyButtonText.text = label;
        buyButton.interactable = canBuy;
    }

    // CHANGED: public so a second click on the inspected node can buy it too
    public void OnBuyClicked()
    {
        if (inspectedAugment == null) return;

        // same calls the nodes used to make directly; the manager still handles cost + validation
        if (inspectedUpgrade == null)
            AugmentManager.Instance.TryUnlockAugment(inspectedAugment);
        else
            AugmentManager.Instance.TryUpgradeAugment(inspectedAugment, inspectedUpgrade.key, inspectedLevel);

        // on success the manager fires OnAugmentUnlocked / OnUpgradeUnlocked, which refreshes this panel
    }

    void HandleAugmentUnlocked(AugmentData augmentData)
    {
        if (augmentData == inspectedAugment) RefreshPanel();
    }

    void HandleUpgradeUnlocked(AugmentData augmentData, StatKey statKey, int newLevel)
    {
        if (augmentData == inspectedAugment) RefreshPanel();
    }
}