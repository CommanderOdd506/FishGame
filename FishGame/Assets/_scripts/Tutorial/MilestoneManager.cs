using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class Milestone
{
    [Tooltip("Unique name. Saved so this milestone never repeats, so don't rename it once players have saves.")]
    public string id;

    [Tooltip("Which counter to watch, e.g. \"FishCaught\".")]
    public string counterKey = "FishCaught";

    [Min(1)] public int requiredAmount = 10;

    [Tooltip("Optional. Plays when the milestone is reached. Everything below happens after it ends.")]
    public DialogueData dialogue;

    [Header("After the dialogue ends")]
    [Tooltip("Permanent changes. Re-applied when a save loads.")]
    public GameObject[] turnOn;
    public GameObject[] turnOff;

    [Tooltip("One-time actions, e.g. open the quest UI. NOT re-run when a save loads.")]
    public UnityEvent onReached;
}

[Serializable]
public class MilestoneCounterSave
{
    public string key;
    public int count;
}

public class MilestoneManager : MonoBehaviour, ISaveable
{
    public static MilestoneManager instance;

    [SerializeField] private List<Milestone> milestones = new List<Milestone>();

    private readonly Dictionary<string, int> counters = new Dictionary<string, int>();
    private readonly HashSet<string> completedIds = new HashSet<string>();
    private readonly List<Milestone> waitingForDialogue = new List<Milestone>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (FishingManager.instance != null)
        {
            FishingManager.instance.FishCaught += HandleFishCaught;
        }

        if (DialogueManager.instance != null)
        {
            DialogueManager.instance.DialogueFinished += HandleDialogueFinished;
        }
    }

    private void OnDestroy()
    {
        if (instance != this) return;

        if (FishingManager.instance != null)
        {
            FishingManager.instance.FishCaught -= HandleFishCaught;
        }

        if (DialogueManager.instance != null)
        {
            DialogueManager.instance.DialogueFinished -= HandleDialogueFinished;
        }
    }

    private void HandleFishCaught(FishData caughtFish, FishVariant variant)
    {
        AddProgress("FishCaught");
    }

    // Report progress from anywhere, e.g. MilestoneManager.instance.AddProgress("FishSold");
    public void AddProgress(string counterKey, int amount = 1)
    {
        // Nothing counts during the intro tutorial
        if (TutorialManager.instance != null && TutorialManager.instance.IsTutorialRunning) return;

        counters[counterKey] = GetCount(counterKey) + amount;
        CheckMilestones(counterKey);
    }

    public int GetCount(string counterKey)
    {
        counters.TryGetValue(counterKey, out int count);
        return count;
    }

    private void CheckMilestones(string counterKey)
    {
        bool anyReached = false;

        foreach (Milestone milestone in milestones)
        {
            if (milestone.counterKey != counterKey) continue;
            if (completedIds.Contains(milestone.id)) continue;
            if (GetCount(counterKey) < milestone.requiredAmount) continue;

            completedIds.Add(milestone.id);
            anyReached = true;

            bool hasDialogue = milestone.dialogue != null && milestone.dialogue.nodes.Count > 0;

            if (hasDialogue && DialogueManager.instance != null)
            {
                waitingForDialogue.Add(milestone);
                DialogueManager.instance.PlayDialogue(milestone.dialogue);
            }
            else
            {
                FinishMilestone(milestone);
            }
        }

        if (anyReached && SaveSystem.instance != null)
        {
            SaveSystem.instance.SaveGame();
        }
    }

    private void HandleDialogueFinished(DialogueData finishedDialogue)
    {
        for (int i = 0; i < waitingForDialogue.Count; i++)
        {
            if (waitingForDialogue[i].dialogue == finishedDialogue)
            {
                Milestone milestone = waitingForDialogue[i];
                waitingForDialogue.RemoveAt(i);
                FinishMilestone(milestone);
                return;
            }
        }
    }

    private void FinishMilestone(Milestone milestone)
    {
        ApplyObjects(milestone);
        milestone.onReached?.Invoke();
    }

    private void ApplyObjects(Milestone milestone)
    {
        SetObjectsActive(milestone.turnOn, true);
        SetObjectsActive(milestone.turnOff, false);
    }

    private void SetObjectsActive(GameObject[] objects, bool isActive)
    {
        if (objects == null) return;

        foreach (GameObject sceneObject in objects)
        {
            if (sceneObject != null) sceneObject.SetActive(isActive);
        }
    }

    public void Save(SaveData saveData)
    {
        saveData.milestoneCounters = new MilestoneCounterSave[counters.Count];

        int index = 0;
        foreach (KeyValuePair<string, int> counter in counters)
        {
            saveData.milestoneCounters[index] = new MilestoneCounterSave { key = counter.Key, count = counter.Value };
            index++;
        }

        saveData.completedMilestones = new string[completedIds.Count];
        completedIds.CopyTo(saveData.completedMilestones);
    }

    public void Load(SaveData saveData)
    {
        counters.Clear();
        completedIds.Clear();
        waitingForDialogue.Clear();

        if (saveData.milestoneCounters != null)
        {
            foreach (MilestoneCounterSave counter in saveData.milestoneCounters)
            {
                counters[counter.key] = counter.count;
            }
        }

        if (saveData.completedMilestones != null)
        {
            foreach (string id in saveData.completedMilestones)
            {
                completedIds.Add(id);
            }
        }

        // Re-apply the permanent object changes of milestones already reached
        foreach (Milestone milestone in milestones)
        {
            if (completedIds.Contains(milestone.id))
            {
                ApplyObjects(milestone);
            }
        }
    }
}