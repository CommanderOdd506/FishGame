using UnityEngine;
using UnityEngine.UI;

// Put on any button that should be locked during the starting tutorial.
public class TutorialLockedUI : MonoBehaviour
{
    public enum LockMode { Disabled, Hidden }

    [SerializeField] private LockMode lockMode = LockMode.Disabled;

    [Tooltip("Matches a key in a TutorialSection's unlock list. Leave empty to unlock when the whole tutorial is done.")]
    [SerializeField] private string unlockKey;

    private Selectable selectable;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();

        if (lockMode == LockMode.Hidden)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }
    }

    private void Start()
    {
        // No tutorial in this scene (e.g. a feature test scene) -> leave the button alone
        if (TutorialManager.instance == null) return;

        TutorialManager.instance.UnlocksChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        if (TutorialManager.instance != null)
        {
            TutorialManager.instance.UnlocksChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        bool unlocked = TutorialManager.instance.IsUnlocked(unlockKey);

        if (lockMode == LockMode.Disabled)
        {
            if (selectable != null) selectable.interactable = unlocked;
        }
        else
        {
            // CanvasGroup instead of SetActive so this script keeps receiving events
            canvasGroup.alpha = unlocked ? 1f : 0f;
            canvasGroup.interactable = unlocked;
            canvasGroup.blocksRaycasts = unlocked;
        }
    }
}