
using UnityEngine;
using UnityEngine.UI;

public class UIHideScreenButton : MonoBehaviour
{
    Button button;
    public bool dockButton;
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
        if (UIManager.Instance.IsLastScreen())
        {
            UIManager.Instance.GoBack();
            if (dockButton) DockSpawnManager.Instance.ReturnToLastDock();

        }
        else
        {
            UIManager.Instance.GoBack();
        }

        AudioManager.instance.PlayOneShot(1);
    }
}
