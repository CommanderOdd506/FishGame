using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;

    [Header("UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI nameText;      // optional
    [SerializeField] private Image npcPortraitImage;
    [SerializeField] private GameObject playerPortrait;     // already has the player sprite on it
    [SerializeField] private string playerName = "You";

    [Header("Settings")]
    [Tooltip("Characters typed per second, used by every dialogue.")]
    [SerializeField] private float charactersPerSecond = 40f;

    [Header("Testing")]
    [SerializeField] private bool playTestDialogueOnStart;
    [SerializeField] private DialogueData testDialogue;

    // Events (fire once when the panel opens / once when the whole queue is empty)
    public event Action DialogueStarted;
    public event Action DialogueEnded;
    public event Action<DialogueNode> NodeStarted;
    public event Action<DialogueData> DialogueFinished; // fires after EACH dialogue in the queue

    private readonly Queue<DialogueData> dialogueQueue = new Queue<DialogueData>();
    private DialogueData currentDialogue;
    private DialogueNode currentNode;
    private Coroutine queueRoutine;

    private bool advanceRequested;
    private bool stepCompleted;

    public bool IsPlaying => queueRoutine != null;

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
        dialoguePanel.SetActive(false);
    }

    private void Start()
    {
        if (playTestDialogueOnStart && testDialogue != null)
        {
            PlayDialogue(testDialogue);
        }
    }

    // Call this from anywhere to show a dialogue. If one is already playing, it waits in line.
    public void PlayDialogue(DialogueData dialogue)
    {
        if (dialogue == null || dialogue.nodes.Count == 0) return;

        dialogueQueue.Enqueue(dialogue);

        if (queueRoutine == null)
        {
            queueRoutine = StartCoroutine(RunQueue());
        }
    }

    // Hook this to a Button covering the dialogue box (works for tap and mouse click).
    public void AdvancePressed()
    {
        if (currentNode != null && currentNode.isSkippable)
        {
            advanceRequested = true;
        }
    }

    // Call this when a tutorial step is done, e.g. DialogueManager.instance.CompleteStep("CastLine");
    public void CompleteStep(string stepKey)
    {
        if (currentNode == null || string.IsNullOrEmpty(currentNode.completionKey)) return;

        if (currentNode.completionKey == stepKey)
        {
            stepCompleted = true;
        }
    }

    private IEnumerator RunQueue()
    {
        dialoguePanel.SetActive(true);
        DialogueStarted?.Invoke();

        while (dialogueQueue.Count > 0)
        {
            currentDialogue = dialogueQueue.Dequeue();

            foreach (DialogueNode node in currentDialogue.nodes)
            {
                currentNode = node;
                advanceRequested = false;
                stepCompleted = false;
                NodeStarted?.Invoke(node);

                ShowSpeaker(node);
                yield return TypeText(node.text);
                yield return WaitForNodeToFinish(node);
            }

            DialogueFinished?.Invoke(currentDialogue);
        }

        currentDialogue = null;
        currentNode = null;
        dialoguePanel.SetActive(false);
        queueRoutine = null;
        DialogueEnded?.Invoke();
    }

    private void ShowSpeaker(DialogueNode node)
    {
        bool playerIsTalking = node.speaker == DialogueSpeaker.Player;

        playerPortrait.SetActive(playerIsTalking);
        npcPortraitImage.gameObject.SetActive(!playerIsTalking);

        if (!playerIsTalking)
        {
            npcPortraitImage.sprite = currentDialogue.npcPortrait;
        }

        if (nameText != null)
        {
            nameText.text = playerIsTalking ? playerName : currentDialogue.npcName;
        }
    }

    private IEnumerator TypeText(string text)
    {
        dialogueText.text = text;
        dialogueText.ForceMeshUpdate();

        int totalCharacters = dialogueText.textInfo.characterCount;
        float charactersShown = 0f;
        dialogueText.maxVisibleCharacters = 0;

        while (dialogueText.maxVisibleCharacters < totalCharacters)
        {
            // A tap while typing just finishes the line instantly
            if (advanceRequested) break;

            charactersShown += charactersPerSecond * Time.unscaledDeltaTime;
            dialogueText.maxVisibleCharacters = Mathf.Min((int)charactersShown, totalCharacters);
            yield return null;
        }

        dialogueText.maxVisibleCharacters = totalCharacters;
        advanceRequested = false; // that tap was used up finishing the line
    }

    private IEnumerator WaitForNodeToFinish(DialogueNode node)
    {
        float timer = 0f;

        while (true)
        {
            if (advanceRequested) break;   // only ever true on skippable nodes
            if (stepCompleted) break;      // tutorial step done

            if (node.useAutoSkip)
            {
                timer += Time.unscaledDeltaTime;
                if (timer >= node.autoSkipTime) break;
            }

            yield return null;
        }
    }
}