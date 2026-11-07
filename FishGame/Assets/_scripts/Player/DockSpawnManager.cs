using System.Collections;
using UnityEngine;

public class DockSpawnManager : MonoBehaviour, ISaveable
{
    public static DockSpawnManager Instance;

    [Header("Biome Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Player")]
    [SerializeField] private BoatController playerBoat;

    private int lastDock = 0;
    private bool hasSpawned;

    private SceneLoader subscribedLoader;

    public int LastDock => lastDock;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        SubscribeToSceneLoader();
    }

    private void Start()
    {
        SubscribeToSceneLoader();

        //failsafe
        if (subscribedLoader != null)
        {
            if (subscribedLoader.IsWorldReady)
                StartCoroutine(SpawnAfterSaveLoad());
        }
        else
        {
            //give SaveSystem.Start() time to load save
            StartCoroutine(SpawnAfterSaveLoad());
        }
    }

    private void OnDisable()
    {
        if (subscribedLoader != null)
            subscribedLoader.WorldReady -= SpawnPlayer;
    }

    private void SubscribeToSceneLoader()
    {
        if (subscribedLoader == null)
            subscribedLoader = SceneLoader.Instance;

        if (subscribedLoader == null)
            return;

        subscribedLoader.WorldReady -= SpawnPlayer;
        subscribedLoader.WorldReady += SpawnPlayer;
    }

    private IEnumerator SpawnAfterSaveLoad()
    {
        yield return null;
        SpawnPlayer();
    }

    private void SpawnPlayer()
    {
        if (hasSpawned)
            return;

        if (playerBoat == null)
            playerBoat = FindFirstObjectByType<BoatController>();

        if (playerBoat == null)
        {
            Debug.LogError("DockSpawnManager: Player boat not found.");
            return;
        }

        hasSpawned = true;

        Debug.Log("Spawning player at saved biome: " + lastDock);
        ReturnToLastDock();
    }

    public void SetLastDock(int dockIndex)
    {
        if (!IsValidBiome(dockIndex))
            return;

        lastDock = dockIndex;

        if (SaveSystem.instance != null)
        {
            SaveSystem.instance.SaveGame();
            SaveSystem.instance.FlushSave();
        }

        Debug.Log("Last dock updated to biome: " + lastDock);
    }

    public void ReturnToLastDock()
    {
        Debug.Log("Returning to last dock: " + lastDock);
        TeleportToBiome(lastDock, false);
    }

    public void TeleportToBiome(int biomeIndex)
    {
        TeleportToBiome(biomeIndex, true);
    }

    private void TeleportToBiome(int biomeIndex, bool updateSave)
    {
        if (!IsValidBiome(biomeIndex))
        {
            Debug.LogError("DockSpawnManager: Invalid biome index: " + biomeIndex);
            return;
        }

        if (playerBoat == null)
            playerBoat = FindFirstObjectByType<BoatController>();

        if (playerBoat == null)
        {
            Debug.LogError("DockSpawnManager: Player boat not found");
            return;
        }

        if (updateSave)
            SetLastDock(biomeIndex);

        playerBoat.TeleportTo(spawnPoints[biomeIndex]);
    }

    private bool IsValidBiome(int biomeIndex)
    {
        return spawnPoints != null
            && biomeIndex >= 0
            && biomeIndex < spawnPoints.Length
            && spawnPoints[biomeIndex] != null;
    }

    public void Save(SaveData saveData)
    {
        saveData.lastDock = lastDock;
    }

    public void Load(SaveData loadData)
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            lastDock = 0;
            return;
        }

        lastDock = Mathf.Clamp(loadData.lastDock, 0, spawnPoints.Length);
    }
}