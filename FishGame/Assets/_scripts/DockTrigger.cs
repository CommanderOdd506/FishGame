using UnityEngine;
using UnityEngine.Events;
public class DockTrigger : MonoBehaviour
{
    public Renderer myRenderer;

    public UnityEvent playerDocked;

    private IInputSource inputSource;
    private bool playerCollided;
    private void Start()
    {
        myRenderer.material.color = Color.red;
    }

    private void Update()
    {
        if (inputSource == null) return;
        InputState input = inputSource.ReadInput();
        if (playerCollided && input.Interact)
        {
            Debug.Log("Player Tried Docking");
            playerDocked?.Invoke();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            myRenderer.material.color = Color.green;
            inputSource = other.GetComponentInParent<IInputSource>();
            playerCollided = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            myRenderer.material.color = Color.red;
            inputSource = null;
            playerCollided = false;
        }
    }
}