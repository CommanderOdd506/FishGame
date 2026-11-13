using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public enum SlotState { Occupied, Empty, Locked }
public class InventorySlot : MonoBehaviour
{

    public TextMeshProUGUI stackCounter;
    public TextMeshProUGUI debugText;
    public Image image;
    public Fish fish;
    public GameObject starIcon;
    public Material starFoilMat;

    private Button button;
    public event Action<InventorySlot> SlotSelected;
    private StarFoilEffect foil;

    private void Awake()
    {
        foil = image.GetComponent<StarFoilEffect>();
    }
    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonSelected);
    }

    public void Draw(SlotState state, Fish fishInput = null, bool showNumber = true, bool fishFound = true)
    {
        fish = fishInput;
        if (fishInput != null)
        {
            fish = fishInput;
        }


        bool isStarFish = state == SlotState.Occupied && fish != null && fish.variant == FishVariant.Star;
        if (starIcon != null) starIcon.SetActive(isStarFish);

        image.material = isStarFish ? starFoilMat : null;
        if (foil != null) foil.enabled = isStarFish;

        switch (state)
        {
            case SlotState.Occupied:
                stackCounter.text = fish.count.ToString();
                image.sprite = fish.data.image;
                image.gameObject.SetActive(true);
                break;
            case SlotState.Locked:
                stackCounter.text = "";
                image.sprite = null;
                image.gameObject.SetActive(false);
                break;
            case SlotState.Empty:
            default:
                stackCounter.text = "";
                image.sprite = null;
                image.gameObject.SetActive(false);
                break;
        }

        if (showNumber != true)
        {
            stackCounter.gameObject.SetActive(false);


        }

        if (fishFound == false)
        {
            debugText.gameObject.SetActive(true);
            image.gameObject.SetActive(false);
        }
        else if (state == SlotState.Occupied)
        {
            debugText.gameObject.SetActive(false);
            image.gameObject.SetActive(true);
        }


    }

    public void OnButtonSelected()
    {
        SlotSelected?.Invoke(this);
    }
}