using UnityEngine;
using UnityEngine.Events;

public class DockTrigger : MonoBehaviour
{
    public Renderer myRenderer;
    public UnityEvent playerDocked;
    public GameObject UIButton;

    private IInputSource inputSource;
    private bool playerCollided;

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

        if (playerCollided && input.Interact)
        {
            Debug.Log("Player Tried to Dock");
            Dock();
        }
    }

    public void Dock()
    {
        Debug.Log("Docked");
        AudioManager.instance.PlayOneShot(17);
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