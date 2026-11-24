using System.Collections.Generic;
using UnityEngine;

public enum DialogueSpeaker { Npc, Player }

[System.Serializable]
public class DialogueNode
{
    public DialogueSpeaker speaker = DialogueSpeaker.Npc;
    [TextArea(2, 5)] public string text;

    [Tooltip("Can the player tap to move past this line? Turn off for tutorial steps.")]
    public bool isSkippable = true;

    [Tooltip("Move on by itself once the timer runs out.")]
    public bool useAutoSkip = false;

    [Tooltip("Seconds to wait AFTER the text finishes typing.")]
    public float autoSkipTime = 3f;

    [Tooltip("Optional. This line also finishes when DialogueManager.instance.CompleteStep(key) is called with this key.")]
    public string completionKey;

    [Tooltip("Tutorial only. How many times the step has to be reported before this line finishes (e.g. 3 fish).")]
    [Min(1)] public int requiredCount = 1;
}

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Dialogue/Dialogue")]
public class DialogueData : ScriptableObject
{
    public string npcName;
    public Sprite npcPortrait;
    public List<DialogueNode> nodes = new List<DialogueNode>();
}