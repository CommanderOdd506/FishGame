using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class BiomeZone : MonoBehaviour
{
    [Header("Biome Settings")]
    [SerializeField] private int biomeIndex;

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        CheckBiome(other);
    }

    private void OnTriggerStay(Collider other)
    {
        CheckBiome(other);
    }

    private void CheckBiome(Collider other)
    {
        BoatController boat = other.GetComponentInParent<BoatController>();

        if (boat == null)
            return;

        if (DockSpawnManager.Instance == null)
            return;

        if (DockSpawnManager.Instance.LastDock == biomeIndex)
            return;

        Debug.Log("Player entered biome: " + biomeIndex);
        DockSpawnManager.Instance.SetLastDock(biomeIndex);
    }
}