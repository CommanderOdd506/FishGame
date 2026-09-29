using UnityEngine;
using UnityEngine.InputSystem;

public class ArtPanel : MonoBehaviour
{
    public GameObject artPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        artPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        Keyboard keyboard = Keyboard.current;

        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            if (artPanel.activeSelf)
            {
                artPanel.SetActive(false);
            }
            else
            {
                artPanel.SetActive(true);
            }
        }
    }
}
