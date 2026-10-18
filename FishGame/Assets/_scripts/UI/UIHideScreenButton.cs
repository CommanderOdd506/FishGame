using UnityEngine;
using UnityEngine.UI;

public class UIHideScreenButton : MonoBehaviour
{

    Button button;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
    // Update is called once per frame
    void OnButtonClicked()
    {
        UIManager.Instance.GoBack();
        AudioManager.instance.PlayOneShot(1);
    }
}
