using UnityEngine;
using UnityEngine.Events;

// Same idea as DockTrigger: sail into the trigger, press Interact, and it opens the casino screen.
// Put this on a trigger collider near the casino. Make one per casino game if you want
// (set casinoScreen to ScreenID.Casino for plinko, ScreenID.CasinoWheel for the wheel).
public class CasinoDockTrigger : MonoBehaviour
{
    public ScreenID casinoScreen;

    // Optional: turns green when the player is in range, red when not
    public Renderer myRenderer;

    // Optional extra hooks (sounds, camera moves, tutorial steps, etc)
    public UnityEvent playerDocked;

    private IInputSource inputSource;
    private bool playerCollided;
    private bool interactWasHeld;

    private void Start()
    {
        SetRendererColor(Color.red);
    }

    private void Update()
    {
        if (inputSource == null) return;

        InputState input = inputSource.ReadInput();

        // Only fire on the frame Interact is first pressed, not every frame it's held
        bool interactPressed = input.Interact && !interactWasHeld;
        interactWasHeld = input.Interact;

        if (!playerCollided || !interactPressed) return;

        // Don't reopen (and reset) the casino if a screen is already open, like mid-spin
        if (UIManager.Instance.HasOpenScreen) return;

        Debug.Log("Player docked at casino");
        UIManager.Instance.ShowScreen(casinoScreen);
        playerDocked?.Invoke();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SetRendererColor(Color.green);
            inputSource = other.GetComponentInParent<IInputSource>();
            playerCollided = true;
            interactWasHeld = true; // ignores an Interact that was already held when entering
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SetRendererColor(Color.red);
            inputSource = null;
            playerCollided = false;
        }
    }

    void SetRendererColor(Color color)
    {
        if (myRenderer != null) myRenderer.material.color = color;
    }
}