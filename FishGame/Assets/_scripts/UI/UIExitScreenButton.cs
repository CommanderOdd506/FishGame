
using UnityEngine;
using UnityEngine.UI;

public class UIExitScreenButton : MonoBehaviour
{
    Button button;

    void Start()
    {
        button = GetComponent<Button>();

        if (button != null)
        {
            button.onClick.AddListener(OnButtonClicked);
        }
    }
    private void OnDestroy()
    {
        button.onClick.AddListener(OnButtonClicked);
    }
    void OnButtonClicked()
    {
        UIManager.Instance.CloseAllScreens();

        DockSpawnManager.Instance.ReturnToLastDock();

        AudioManager.instance.PlayOneShot(1);
    }
}
