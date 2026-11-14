using System.Collections;
using UnityEngine;

public class MechanicTreeHandler : MonoBehaviour
{
    public AugmentData[] augments;

    // 5 trees and 5 slots, in order: offscreen left, left, center, right, offscreen right
    public AugmentTree[] trees;
    public RectTransform[] slots;

    public float slideDuration = 0.3f;

    private AugmentTree[] treesInSlots;
    private int centerIndex = 0;
    private bool isSliding = false;

    const int centerSlot = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        treesInSlots = (AugmentTree[])trees.Clone();

        for (int slotIndex = 0; slotIndex < treesInSlots.Length; slotIndex++)
        {
            AugmentTree tree = treesInSlots[slotIndex];
            tree.InitializeTree(GetAugmentForSlot(slotIndex));
            PlaceTree(tree, slotIndex);

            // clicking a side tree pulls it into the middle
            tree.navigateButton.onClick.AddListener(() => OnTreeClicked(tree));
        }
        UpdateCenteredTree();
    }

    // hook these up to the arrow buttons
    public void Next() => Shift(1);
    public void Previous() => Shift(-1);

    void OnTreeClicked(AugmentTree tree)
    {
        int slotIndex = System.Array.IndexOf(treesInSlots, tree);
        if (slotIndex == centerSlot - 1) Previous();
        else if (slotIndex == centerSlot + 1) Next();
    }

    void Shift(int direction)
    {
        if (isSliding) return;

        // ADDED: close the inspect panel so it doesn't keep showing an augment that slid away
        if (AugmentInspectPanel.Instance != null) AugmentInspectPanel.Instance.Close();

        centerIndex = WrapIndex(centerIndex + direction);

        // the offscreen tree on one side jumps to the offscreen slot on the other side
        int lastSlot = treesInSlots.Length - 1;
        int recycledSlot;
        AugmentTree recycledTree;

        if (direction > 0)
        {
            recycledTree = treesInSlots[0];
            for (int slotIndex = 0; slotIndex < lastSlot; slotIndex++)
            {
                treesInSlots[slotIndex] = treesInSlots[slotIndex + 1];
            }
            recycledSlot = lastSlot;
        }
        else
        {
            recycledTree = treesInSlots[lastSlot];
            for (int slotIndex = lastSlot; slotIndex > 0; slotIndex--)
            {
                treesInSlots[slotIndex] = treesInSlots[slotIndex - 1];
            }
            recycledSlot = 0;
        }
        treesInSlots[recycledSlot] = recycledTree;

        //repopulate the recycled tree with its new augment while it's offscreen
        recycledTree.InitializeTree(GetAugmentForSlot(recycledSlot));
        PlaceTree(recycledTree, recycledSlot);

        StartCoroutine(SlideTrees(direction));
    }

    IEnumerator SlideTrees(int direction)
    {
        isSliding = true;
        UpdateCenteredTree();

        float time = 0;
        while (time < slideDuration)
        {
            // unscaled so it still works if the game is paused while the menu is open
            time += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(time / slideDuration);

            for (int slotIndex = 0; slotIndex < treesInSlots.Length; slotIndex++)
            {
                int fromSlot = slotIndex + direction;

                // the recycled tree has no slot to come from, it was already placed
                if (fromSlot < 0 || fromSlot >= slots.Length) continue;

                Transform treeTransform = treesInSlots[slotIndex].transform;
                treeTransform.position = Vector3.Lerp(slots[fromSlot].position, slots[slotIndex].position, progress);
                treeTransform.localScale = Vector3.Lerp(slots[fromSlot].localScale, slots[slotIndex].localScale, progress);
            }
            yield return null;
        }

        isSliding = false;
        UpdateCenteredTree();

        // ADDED: every tree that isn't centered is off screen now, so reset it to the bottom for when it comes back
        for (int slotIndex = 0; slotIndex < treesInSlots.Length; slotIndex++)
        {
            if (slotIndex != centerSlot) treesInSlots[slotIndex].ScrollToBottom();
        }
    }

    void PlaceTree(AugmentTree tree, int slotIndex)
    {
        tree.transform.position = slots[slotIndex].position;
        tree.transform.localScale = slots[slotIndex].localScale;
    }

    // only the center tree can be bought from, and only when it's not moving
    void UpdateCenteredTree()
    {
        for (int slotIndex = 0; slotIndex < treesInSlots.Length; slotIndex++)
        {
            treesInSlots[slotIndex].SetCentered(slotIndex == centerSlot && !isSliding);
        }
    }

    AugmentData GetAugmentForSlot(int slotIndex)
    {
        return augments[WrapIndex(centerIndex + slotIndex - centerSlot)];
    }

    // keeps the index looping in both directions, even when negative
    int WrapIndex(int index)
    {
        return ((index % augments.Length) + augments.Length) % augments.Length;
    }
}