using UnityEngine;

public class ActionInputSource : MonoBehaviour, IInputSource
{
    private PlayerControls controls;
    [Header("Look")]
    [SerializeField] private TouchSwipeArea swipeArea;
    [SerializeField] private float swipeDegreesPerScreenHeight = 180f;
    [SerializeField] private float stickLookSpeed = 120f;
    private void Awake()
    {
        controls = new PlayerControls();
        swipeArea = FindObjectOfType<TouchSwipeArea>();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
    }

    private void OnDisable()
    {
        controls.Player.Disable();
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    public InputState ReadInput()
    {

        InputState state = new InputState();
        state.Move = controls.Player.Move.ReadValue<Vector2>();
        state.Interact = controls.Player.Interact.WasPressedThisFrame();
        state.StartFishing = controls.Player.StartFishing.WasPressedThisFrame();
        state.OpenInventory = controls.Player.OpenInventory.WasPressedThisFrame();

        if (controls.Player.Pause.WasPressedThisFrame())
        {
            SceneLoader.Instance.ReturnToMainMenu();
        }

        // Stick is a held rate, so it scales with time
        Vector2 stickLook = controls.Player.Look.ReadValue<Vector2>();
        Vector2 lookDegrees = stickLook * stickLookSpeed * Time.deltaTime;

        // Swipe is already a per-frame distance, so no deltaTime.
        // Dividing by screen height makes it feel the same on every phone.
        if (swipeArea != null)
        {
            Vector2 swipePixels = swipeArea.GetDragDeltaThisFrame();
            lookDegrees += swipePixels / Screen.height * swipeDegreesPerScreenHeight;
        }

        state.Look = lookDegrees;
        return state;
    }
}