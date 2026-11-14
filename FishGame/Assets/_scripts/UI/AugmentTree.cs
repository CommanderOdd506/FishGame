using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AugmentTree : MonoBehaviour
{

    public float nodeXSpacing = 150f;
    public float nodeYSpacing = 150f;
    public GameObject treeNodePrefab;
    public float intialYStep = 50f;

    public Transform rootTransform;
    private AugmentTreeNode rootAugmentNode;

    // CanvasGroup on the rootTransform object, turns the nodes off when this tree isn't centered
    public CanvasGroup nodeGroup;
    // invisible button behind the nodes, used to pull this tree into the middle
    public Button navigateButton;

    // ADDED: the scroll view this tree sits in, snapped back to the bottom when the tree leaves the center
    public ScrollRect scrollRect;

    // ADDED: lines connecting the nodes. linePrefab is just a UI Image (any sprite or plain color)
    public GameObject linePrefab;
    public float lineThickness = 8f;
    // ADDED: lines stop at each node's edge instead of running under it. Positive = gap, negative = tuck under a bit
    public float lineEdgePadding = 0f;
    // ADDED: node art is a circle, so measure to the circle's edge instead of the square rect's corner
    public bool roundNodes = true;

    private AugmentData currentData;
    private List<List<AugmentTreeNode>> columnNodes = new List<List<AugmentTreeNode>>();

    void Start()
    {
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

        ClearTree();

        currentData = data;
        columnNodes.Clear();

        //make node for root
        GameObject rootNode = Instantiate(treeNodePrefab, rootTransform);
        AugmentTreeNode rootTreeNode = rootNode.GetComponent<AugmentTreeNode>();
        rootTreeNode.InitializeNode(data, cost: data.cost);
        rootAugmentNode = rootTreeNode;
        RectTransform rootRect = rootNode.GetComponent<RectTransform>();
        Vector2 rootPos = rootRect.anchoredPosition;
        int columnCount = data.upgrades.Length;

        for (int columnIndex = 0; columnIndex < columnCount; columnIndex++)
        {
            var upgrade = data.upgrades[columnIndex];

            List<AugmentTreeNode> nodesInColumn = new List<AugmentTreeNode>();
            columnNodes.Add(nodesInColumn);

            if (upgrade == null || upgrade.levelEntries == null) continue;

            float x = (columnIndex - (columnCount - 1) / 2f) * nodeXSpacing;

            // ADDED: each column's line starts at the root, then chains node to node going up
            RectTransform previousNodeRect = rootRect;

            for (int levelIndex = 0; levelIndex < upgrade.levelEntries.Length; levelIndex++)
            {
                GameObject childNode = Instantiate(treeNodePrefab, rootNode.transform.parent);
                AugmentTreeNode childTreeNode = childNode.GetComponent<AugmentTreeNode>();
                childTreeNode.InitializeNode(data, upgrade, levelIndex, upgrade.levelEntries[levelIndex].cost);
                nodesInColumn.Add(childTreeNode);

                float y = (levelIndex + 1) * nodeYSpacing + intialYStep;

                RectTransform rt = childNode.GetComponent<RectTransform>();
                rt.anchoredPosition = rootPos + new Vector2(x, y);

                DrawLine(previousNodeRect, rt);
                previousNodeRect = rt;
            }
        }
        RefreshAllColumns();
    }

    // ADDED: stretches a line from the edge of one node to the edge of another,
    // so nothing is hidden underneath a node when it goes see-through
    void DrawLine(RectTransform fromNode, RectTransform toNode)
    {
        if (linePrefab == null) return;

        GameObject line = Instantiate(linePrefab, rootTransform);
        line.transform.SetAsFirstSibling(); // draw behind the nodes

        RectTransform lineRect = line.GetComponent<RectTransform>();

        // use the same anchors as the nodes so the positions line up
        lineRect.anchorMin = fromNode.anchorMin;
        lineRect.anchorMax = fromNode.anchorMax;

        // pivot on the left edge so the line grows out from the starting node
        lineRect.pivot = new Vector2(0f, 0.5f);

        Vector2 centerToCenter = toNode.anchoredPosition - fromNode.anchoredPosition;
        Vector2 direction = centerToCenter.normalized;

        // move each end out from the node's center to its edge
        float startTrim = DistanceToEdge(fromNode, direction) + lineEdgePadding;
        float endTrim = DistanceToEdge(toNode, direction) + lineEdgePadding;
        float lineLength = centerToCenter.magnitude - startTrim - endTrim;

        // nodes are touching/overlapping, nothing to draw
        if (lineLength <= 0f)
        {
            Destroy(line);
            return;
        }

        lineRect.anchoredPosition = fromNode.anchoredPosition + direction * startTrim;
        lineRect.sizeDelta = new Vector2(lineLength, lineThickness);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        lineRect.localRotation = Quaternion.Euler(0f, 0f, angle);
        lineRect.localScale = Vector3.one;
    }

    // how far from a node's center to the edge of its rect, going in this direction
    float DistanceToEdge(RectTransform node, Vector2 direction)
    {
        Vector2 halfSize = node.rect.size * 0.5f;

        // circle: same distance in every direction
        if (roundNodes) return Mathf.Min(halfSize.x, halfSize.y);

        float distanceToSide = Mathf.Abs(direction.x) > 0.0001f ? halfSize.x / Mathf.Abs(direction.x) : float.MaxValue;
        float distanceToTopOrBottom = Mathf.Abs(direction.y) > 0.0001f ? halfSize.y / Mathf.Abs(direction.y) : float.MaxValue;

        return Mathf.Min(distanceToSide, distanceToTopOrBottom);
    }

    // removes the old nodes so this tree can be reused for a different augment
    void ClearTree()
    {
        foreach (Transform child in rootTransform)
        {
            Destroy(child.gameObject);
        }
    }

    public void SetCentered(bool isCentered)
    {
        nodeGroup.interactable = isCentered;
        nodeGroup.blocksRaycasts = isCentered;
    }

    // ADDED: called by MechanicTreeHandler once this tree has slid off screen
    public void ScrollToBottom()
    {
        if (scrollRect == null) return;
        scrollRect.velocity = Vector2.zero;           // stop any leftover fling
        scrollRect.verticalNormalizedPosition = 0f;   // 0 = bottom, 1 = top
    }

    void HandleAugmentUnlocked(AugmentData augmentData)
    {
        if (augmentData != currentData) return;
        rootAugmentNode.Refresh();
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