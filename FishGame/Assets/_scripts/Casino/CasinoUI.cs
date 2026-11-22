using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum CasinoState { NoFish, Selecting, Swinging, Dropping, Result }

// Same setup as InventoryUI: put this on an always-active object,
// and drag the casino panel into casinoPanel. Add it to UIManager's Screens array.
public class CasinoUI : MonoBehaviour, IScreen
{
    [SerializeField] private ScreenID screenID;
    public ScreenID ScreenID => screenID;

    [SerializeField] private GameObject casinoPanel;

    [Header("Buttons")]
    public Button playButton;
    public Button selectFishButton;

    [Header("Popups")]
    public CasinoFishSelectPanel fishSelectPanel;
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;

    [Header("Plinko")]
    public PlinkoDropper dropper;
    public float stuckTimeout = 8f;

    [Header("Rewards")]
    public PlayerWallet playerWallet;
    public FishData[] casinoFishPool;
    public FishVariant casinoFishVariant = FishVariant.Normal;

    [Header("Testing (turn off for real builds)")]
    public bool openOnStart = false;
    public FishData testStarFish;
    public int testStarFishAmount = 3;

    private CasinoState state;
    private Fish selectedFish;
    private int droppedFishPrice;
    private float dropTimer;
    private bool openedWithoutUIManager;

    void Start()
    {
        if (!openOnStart) return;

        if (testStarFish != null)
            FishingManager.instance.inventory.TryAddFish(testStarFish, FishVariant.Star, testStarFishAmount);

        openedWithoutUIManager = true;
        OnShow();
    }

    // Right-click the CasinoUI component header in Play mode to open/close it.
    [ContextMenu("Test Open Casino")]
    void TestOpen()
    {
        openedWithoutUIManager = true;
        OnShow();
    }

    [ContextMenu("Test Close Casino")]
    void TestClose()
    {
        OnHide();
    }

    //interface

    public void OnShow()
    {
        casinoPanel.SetActive(true);
        dropper.LandedInSlot -= OnLandedInSlot; // stops a double subscribe if OnShow runs twice
        dropper.LandedInSlot += OnLandedInSlot;
        ResetRound();
    }

    public void OnHide()
    {
        dropper.LandedInSlot -= OnLandedInSlot;
        ResetRound();
        casinoPanel.SetActive(false);
    }

    void Update()
    {
        if (state != CasinoState.Dropping) return;

        dropTimer += Time.deltaTime;
        if (dropTimer >= stuckTimeout)
        {
            dropper.Nudge();
            dropTimer = 0f;
        }
    }

    // ---------- Buttons ----------

    public void SelectFishButton()
    {
        if (state != CasinoState.NoFish && state != CasinoState.Swinging) return;

        fishSelectPanel.Show();
        SetState(CasinoState.Selecting);
    }

    public void PlayButton()
    {
        if (state != CasinoState.Swinging || selectedFish == null) return;

        // Cache everything BEFORE removing. RemoveFish redraws the grid and can shift slots.
        Fish fishToDrop = selectedFish;
        droppedFishPrice = fishToDrop.Price;
        selectedFish = null;

        FishingManager.instance.inventory.RemoveFish(fishToDrop, 1);

        dropTimer = 0f;
        dropper.Drop();
        SetState(CasinoState.Dropping);
    }

    public void FinishButton()
    {
        // Close the result popup, stay in the casino with an empty board
        resultPanel.SetActive(false);
        dropper.Hide();
        SetState(CasinoState.NoFish);
    }


    public void SelectAnotherFishButton()
    {
        resultPanel.SetActive(false);
        dropper.Hide();
        SetState(CasinoState.NoFish);
        SelectFishButton();
    }

    // ---------- Called by CasinoFishSelectPanel ----------

    public void SelectFish(Fish fish)
    {
        if (state != CasinoState.Selecting || fish == null) return;

        selectedFish = fish;
        fishSelectPanel.Hide();
        dropper.ShowFish(fish);
        SetState(CasinoState.Swinging);
    }

    public void CancelSelectFish()
    {
        if (state != CasinoState.Selecting) return;

        fishSelectPanel.Hide();
        SetState(selectedFish != null ? CasinoState.Swinging : CasinoState.NoFish);
    }

    // ---------- Plinko result ----------

    void OnLandedInSlot(PlinkoSlot slot)
    {
        if (state != CasinoState.Dropping) return;

        resultText.text = GiveReward(slot);
        resultPanel.SetActive(true);
        SetState(CasinoState.Result);
    }

    string GiveReward(PlinkoSlot slot)
    {
        switch (slot.rewardType)
        {
            case PlinkoRewardType.Multiplier:
                int payout = Mathf.RoundToInt(droppedFishPrice * slot.multiplier);
                playerWallet.TryAdd(payout);
                return "x" + slot.multiplier + "! You won " + payout + "!";

            case PlinkoRewardType.CasinoFish:
                if (casinoFishPool == null || casinoFishPool.Length == 0)
                    return "No casino fish set up!";

                FishData prizeFish = casinoFishPool[Random.Range(0, casinoFishPool.Length)];
                bool wasAdded = FishingManager.instance.inventory.TryAddFish(prizeFish, casinoFishVariant);

                return wasAdded
                    ? "You won a " + prizeFish.name + "!"
                    : "You won a " + prizeFish.name + "... but your inventory is full!";

            case PlinkoRewardType.Nothing:
            default:
                return "Nothing this time...";
        }
    }

    // ---------- Helpers ----------

    void ResetRound()
    {
        selectedFish = null;
        dropper.Hide();
        fishSelectPanel.Hide();
        resultPanel.SetActive(false);
        SetState(CasinoState.NoFish);
    }

    void SetState(CasinoState newState)
    {
        state = newState;
        playButton.interactable = state == CasinoState.Swinging;
        selectFishButton.interactable = state == CasinoState.NoFish || state == CasinoState.Swinging;
    }
}