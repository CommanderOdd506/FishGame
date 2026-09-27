using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum SlotState { Occupied, Empty, Locked }
public class InventorySlot : MonoBehaviour
{

    public TextMeshProUGUI stackCounter;
    public TextMeshProUGUI debugText;
    public Image image;

    public void Draw(SlotState state, Fish fish = null)
    {
        switch (state)
        {
            case SlotState.Occupied:
                stackCounter.text = fish.count.ToString();
                debugText.text = "";
                image.sprite = fish.data.image;
                image.gameObject.SetActive(true);
                break;
            case SlotState.Locked:
                stackCounter.text = "";
                debugText.text = "Locked";
                image.sprite = null;
                image.gameObject.SetActive(false);
                break;
            case SlotState.Empty:
            default:
                stackCounter.text = "";
                debugText.text = "Empty";
                image.sprite = null;
                image.gameObject.SetActive(false);
                break;
        }

    }
}