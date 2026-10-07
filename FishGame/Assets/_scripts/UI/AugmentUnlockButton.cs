using UnityEngine;
using UnityEngine.UI;
public class AugmentUnlockButton : MonoBehaviour
{
    private Button button;
    public AugmentData augmentData;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(ButtonPressed);
    }

    private void ButtonPressed()
    {
        if (button == null || augmentData == null) return;
        AugmentManager.Instance.UnlockAugment(augmentData);
    }
}
