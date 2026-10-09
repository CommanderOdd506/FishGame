using TreeEditor;
using UnityEngine;

public class AugmentTree : MonoBehaviour
{
    public GameObject treeNodePrefab;

    public TreeNode[] treeNodes;
    public AugmentData testData;

    public Transform rootTransform;

    void Start()
    {
        InitializeTree(testData);
    }

    public void InitializeTree(AugmentData data)
    {
        if (data == null) return;
        if (treeNodePrefab == null) return;

        //make node for root
        GameObject rootNode = Instantiate(treeNodePrefab, rootTransform);

        foreach(var upgrade in data.upgrades)
        {

        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
