using UnityEngine;
using UnityEngine.Events;

// Same as DockTrigger, but opens a casino screen.
// Sail into the trigger, then press Interact OR tap the UIButton (hook its OnClick to Dock()).
// Set casinoScreen to ScreenID.Casino for plinko, ScreenID.CasinoWheel for the wheel.
public class CasinoDockTrigger : MonoBehaviour
{
    public ScreenID casinoScreen;
    public Renderer myRenderer;
    public UnityEvent playerDocked;
    public GameObject UIButton;

    private IInputSource inputSource;
    private bool playerCollided;
    private bool interactWasHeld;

    private void Start()
    {
        if (myRenderer != null)
            myRenderer.material.color = Color.red;
    }

    private void Update()
    {
        if (inputSource == null)
            return;

        InputState input = inputSource.ReadInput();

        // Only fire on the frame Interact is first pressed, not every frame it's held
        bool interactPressed = input.Interact && !interactWasHeld;
        interactWasHeld = input.Interact;

        if (playerCollided && interactPressed)
        {
            Debug.Log("Player Tried to Dock at Casino");
            Dock();
        }
    }

    // Hook the UIButton's OnClick to this
    public void Dock()
    {
        // Don't reopen (and reset) the casino if a screen is already open, like mid-spin
        if (UIManager.Instance.HasOpenScreen)
            return;

        Debug.Log("Docked at Casino");
        UIManager.Instance.ShowScreen(casinoScreen);
        playerDocked?.Invoke();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player"))
            return;

        if (myRenderer != null)
            myRenderer.material.color = Color.green;

        inputSource = other.GetComponentInParent<IInputSource>();
        playerCollided = true;
        interactWasHeld = true; // ignores an Interact that was already held when entering

        if (UIButton != null)
            UIButton.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag("Player"))
            return;

        if (myRenderer != null)
            myRenderer.material.color = Color.red;

        inputSource = null;
        playerCollided = false;

        if (UIButton != null)
            UIButton.SetActive(false);
    }
}