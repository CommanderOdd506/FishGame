using UnityEngine;

public class FishingHotspot : MonoBehaviour

{
    public Renderer myRenderer;
    public FishData[] fish;

    private void Start()
    {
        myRenderer.material.color = Color.red;
    }

    // 2. Change the color directly

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            FishingManager.instance.SetHotspot(true, this);
            myRenderer.material.color = Color.green;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            FishingManager.instance.SetHotspot(false, this);
            myRenderer.material.color = Color.red;
        }
    }
}
