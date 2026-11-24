using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class TutorialSection
{
    public DialogueData dialogue;

    [Tooltip("UI unlock keys that turn on when this section starts, e.g. \"Inventory\".")]
    public List<string> unlockOnStart = new List<string>();

    [Header("When this section STARTS")]
    public GameObject[] turnOnAtStart;
    public GameObject[] turnOffAtStart;

    [Header("When this section ENDS")]
    public GameObject[] turnOnAtEnd;
    public GameObject[] turnOffAtEnd;
}

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager instance;

    private const string SaveKey = "TutorialSectionIndex";

    [Tooltip("Plays in order, one after another.")]
    [SerializeField] private List<TutorialSection> sections = new List<TutorialSection>();

    [Tooltip("Turned off until the whole tutorial is finished.")]
    [SerializeField] private GameObject[] inactiveUntilFinished;

    [Tooltip("On during the tutorial, turned off for good once it's finished.")]
    [SerializeField] private GameObject[] tutorialProps;

    [Header("Testing")]
    [SerializeField] private bool resetProgressOnPlay;
    [SerializeField] private bool skipTutorial;

    // TutorialLockedUI listens to this to refresh itself
    public event Action UnlocksChanged;

    public bool IsFinished => currentSectionIndex >= sections.Count;

    private int currentSectionIndex;
    private bool sectionIsPlaying;
    private readonly HashSet<string> unlockedKeys = new HashSet<string>();
    private readonly Dictionary<string, int> stepCounts = new Dictionary<string, int>();
    private DialogueNode currentNode;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (resetProgressOnPlay)
        {
            PlayerPrefs.DeleteKey(SaveKey);
        }

        currentSectionIndex = skipTutorial ? sections.Count : PlayerPrefs.GetInt(SaveKey, 0);

        // Replay sections the player already got through (loading a save mid-tutorial),
        // in order, so every object ends up in the right on/off state
        for (int i = 0; i < currentSectionIndex && i < sections.Count; i++)
        {
            foreach (string key in sections[i].unlockOnStart)
            {
                unlockedKeys.Add(key);
            }
            ApplySectionStart(sections[i]);
            ApplySectionEnd(sections[i]);
        }

        SetObjectsActive(inactiveUntilFinished, IsFinished);
        SetObjectsActive(tutorialProps, !IsFinished);
    }

    private void ApplySectionStart(TutorialSection section)
    {
        SetObjectsActive(section.turnOnAtStart, true);
        SetObjectsActive(section.turnOffAtStart, false);
    }

    private void ApplySectionEnd(TutorialSection section)
    {
        SetObjectsActive(section.turnOnAtEnd, true);
        SetObjectsActive(section.turnOffAtEnd, false);
    }

    private void SetObjectsActive(GameObject[] objects, bool isActive)
    {
        if (objects == null) return;

        foreach (GameObject sceneObject in objects)
        {
            if (sceneObject != null) sceneObject.SetActive(isActive);
        }
    }

    private void Start()
    {
        DialogueManager.instance.DialogueEnded += HandleDialogueEnded;
        DialogueManager.instance.NodeStarted += HandleNodeStarted;

        if (FishingManager.instance != null)
        {
            FishingManager.instance.FishCaught += HandleFishCaught;
        }

        PlayCurrentSection();
    }

    private void OnDestroy()
    {
        if (instance != this) return;

        if (DialogueManager.instance != null)
        {
            DialogueManager.instance.DialogueEnded -= HandleDialogueEnded;
            DialogueManager.instance.NodeStarted -= HandleNodeStarted;
        }

        if (FishingManager.instance != null)
        {
            FishingManager.instance.FishCaught -= HandleFishCaught;
        }
    }

    private void HandleFishCaught(FishData caughtFish, FishVariant variant)
    {
        ReportStep("CatchFish");
    }

    // Anything in the game reports actions here, e.g. ReportStep("OpenInventory").
    // Each report adds 1 to that step's count. Steps done early are remembered,
    // so the line finishes as soon as it shows up.
    public void ReportStep(string stepKey)
    {
        stepCounts.TryGetValue(stepKey, out int count);
        stepCounts[stepKey] = count + 1;

        TryCompleteCurrentNode();
    }

    // Empty key = locked until the whole tutorial is finished
    public bool IsUnlocked(string unlockKey)
    {
        if (IsFinished) return true;
        return !string.IsNullOrEmpty(unlockKey) && unlockedKeys.Contains(unlockKey);
    }

    private void PlayCurrentSection()
    {
        if (IsFinished) return;

        TutorialSection section = sections[currentSectionIndex];

        foreach (string key in section.unlockOnStart)
        {
            unlockedKeys.Add(key);
        }
        UnlocksChanged?.Invoke();
        ApplySectionStart(section);

        sectionIsPlaying = true;
        DialogueManager.instance.PlayDialogue(section.dialogue);
    }

    private void HandleDialogueEnded()
    {
        if (!sectionIsPlaying) return;

        sectionIsPlaying = false;
        ApplySectionEnd(sections[currentSectionIndex]);
        currentSectionIndex++;
        PlayerPrefs.SetInt(SaveKey, currentSectionIndex);

        if (IsFinished)
        {
            UnlocksChanged?.Invoke(); // unlocks everything left
            SetObjectsActive(inactiveUntilFinished, true);
            SetObjectsActive(tutorialProps, false);
        }
        else
        {
            PlayCurrentSection();
        }
    }

    private void HandleNodeStarted(DialogueNode node)
    {
        currentNode = node;
        TryCompleteCurrentNode();
    }

    private void TryCompleteCurrentNode()
    {
        if (currentNode == null || string.IsNullOrEmpty(currentNode.completionKey)) return;

        stepCounts.TryGetValue(currentNode.completionKey, out int count);
        int requiredCount = Mathf.Max(1, currentNode.requiredCount);

        if (count >= requiredCount)
        {
            DialogueManager.instance.CompleteStep(currentNode.completionKey);
        }
    }
}