using System.Collections.Generic;
using UnityEngine;

public class AugmentTree : MonoBehaviour
{

    public float nodeXSpacing = 150f;
    public float nodeYSpacing = 150f;
    public GameObject treeNodePrefab;

    public AugmentData testData;

    public Transform rootTransform;
    private AugmentData currentData;
    private List<List<AugmentTreeNode>> columnNodes = new List<List<AugmentTreeNode>>();

    void Start()
    {
        InitializeTree(testData);

        if (AugmentManager.Instance != null)
        {
            AugmentManager.Instance.OnAugmentUnlocked += HandleAugmentUnlocked;
            AugmentManager.Instance.OnUpgradeUnlocked += HandleUpgradeUnlocked;
        }
    }
    void OnDestroy()
    {
        if (AugmentManager.Instance != null)
        {
            AugmentManager.Instance.OnAugmentUnlocked -= HandleAugmentUnlocked;
            AugmentManager.Instance.OnUpgradeUnlocked -= HandleUpgradeUnlocked;
        }
    }
    public void InitializeTree(AugmentData data)
    {
        if (data == null || data.upgrades == null) return;
        if (treeNodePrefab == null) return;

        currentData = data;
        columnNodes.Clear();

        //make node for root
        GameObject rootNode = Instantiate(treeNodePrefab, rootTransform);
        AugmentTreeNode rootTreeNode = rootNode.GetComponent<AugmentTreeNode>();
        rootTreeNode.InitializeNode(data);
        Vector2 rootPos = rootNode.GetComponent<RectTransform>().anchoredPosition;
        int columnCount = data.upgrades.Length;

        for (int columnIndex = 0; columnIndex < columnCount; columnIndex++)
        {
            var upgrade = data.upgrades[columnIndex];

            List<AugmentTreeNode> nodesInColumn = new List<AugmentTreeNode>();
            columnNodes.Add(nodesInColumn);

            if (upgrade == null || upgrade.levelEntries == null) continue;

            float x = (columnIndex - (columnCount - 1) / 2f) * nodeXSpacing;

            for (int levelIndex = 0; levelIndex < upgrade.levelEntries.Length; levelIndex++)
            {
                GameObject childNode = Instantiate(treeNodePrefab, rootNode.transform.parent);
                AugmentTreeNode childTreeNode = childNode.GetComponent<AugmentTreeNode>();
                childTreeNode.InitializeNode(data, upgrade, levelIndex);
                nodesInColumn.Add(childTreeNode);

                float y = (levelIndex + 1) * nodeYSpacing;

                RectTransform rt = childNode.GetComponent<RectTransform>();
                rt.anchoredPosition = rootPos + new Vector2(x, y);
            }
        }
        RefreshAllColumns();
    }
    void HandleAugmentUnlocked(AugmentData augmentData)
    {
        if (augmentData != currentData) return;
        RefreshAllColumns();
    }

    void HandleUpgradeUnlocked(AugmentData augmentData, StatKey statKey, int newUnlockedCount)
    {
        if (augmentData != currentData) return;

        for (int columnIndex = 0; columnIndex < currentData.upgrades.Length; columnIndex++)
        {
            var upgrade = currentData.upgrades[columnIndex];
            if (upgrade != null && upgrade.key == statKey)
            {
                RefreshColumn(columnIndex);
                return;
            }
        }
    }

    void RefreshAllColumns()
    {
        for (int columnIndex = 0; columnIndex < columnNodes.Count; columnIndex++)
        {
            RefreshColumn(columnIndex);
        }
    }

    void RefreshColumn(int columnIndex)
    {
        var upgrade = currentData.upgrades[columnIndex];
        if (upgrade == null || AugmentManager.Instance == null) return;

        int unlockedCount = AugmentManager.Instance.GetUnlockedLevel(currentData, upgrade.key);
        bool augmentUnlocked = AugmentManager.Instance.IsAugmentUnlocked(currentData);

        foreach (var node in columnNodes[columnIndex])
        {
            node.Refresh(unlockedCount, augmentUnlocked);
        }
    }
}
