using UnityEngine;

public class DockTrigger : MonoBehaviour
{
    public Renderer myRenderer;

    private void Start()
    {
        myRenderer.material.color = Color.red;
    }

    // 2. Change the color directly

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            myRenderer.material.color = Color.green;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            myRenderer.material.color = Color.red;
        }
    }
}