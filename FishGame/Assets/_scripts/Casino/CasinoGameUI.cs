using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum CasinoState { NoFish, Selecting, Ready, Playing, Result }

// Everything every casino game shares: screen show/hide, buttons, fish picker,
// removing the fish on Play, result popup and payout.
// Each game (PlinkoUI, WheelUI) only fills in the three abstract methods
// and calls FinishRound when it has a result.
public abstract class CasinoGameUI : MonoBehaviour, IScreen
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

    [Header("Rewards")]
    public PlayerWallet playerWallet;
    public FishData[] casinoFishPool;
    public FishVariant casinoFishVariant = FishVariant.Normal;

    [Header("Testing (turn off for real builds)")]
    public bool openOnStart = false;

    protected CasinoState state;
    protected Fish selectedFish;
    private int playedFishPrice;

    // ---------- What each game fills in ----------

    // A fish was picked. Show it (plinko: start swinging, wheel: show the image).
    protected abstract void ShowSelectedFish(Fish fish);

    // Play was pressed. The fish is already removed from the inventory.
    protected abstract void StartGame();

    // Put the game back to empty (hide fish, reset board, etc).
    protected abstract void ClearGame();

    // ---------- Screen ----------

    protected virtual void Start()
    {
        if (openOnStart) OnShow();
    }

    public virtual void OnShow()
    {
        casinoPanel.SetActive(true);
        ResetRound();
    }

    public virtual void OnHide()
    {
        ResetRound();
        casinoPanel.SetActive(false);
    }

    // Right-click the component header in Play mode
    [ContextMenu("Test Open Casino")]
    void TestOpen() { OnShow(); }

    [ContextMenu("Test Close Casino")]
    void TestClose() { OnHide(); }

    // ---------- Buttons ----------

    public void SelectFishButton()
    {
        if (state != CasinoState.NoFish && state != CasinoState.Ready) return;

        fishSelectPanel.Show();
        SetState(CasinoState.Selecting);
    }

    public void PlayButton()
    {
        if (state != CasinoState.Ready || selectedFish == null) return;

        // Cache everything BEFORE removing. RemoveFish redraws the grid and can shift slots.
        Fish fishToPlay = selectedFish;
        playedFishPrice = fishToPlay.Price;
        selectedFish = null;

        FishingManager.instance.inventory.RemoveFish(fishToPlay, 1);

        SetState(CasinoState.Playing);
        StartGame();
    }

    // Closes the result popup and stays in the casino with an empty game
    public void FinishButton()
    {
        resultPanel.SetActive(false);
        ClearGame();
        SetState(CasinoState.NoFish);
    }

    public void SelectAnotherFishButton()
    {
        FinishButton();
        SelectFishButton();
    }

    // ---------- Called by CasinoFishSelectPanel ----------

    public void SelectFish(Fish fish)
    {
        if (state != CasinoState.Selecting || fish == null) return;

        selectedFish = fish;
        fishSelectPanel.Hide();
        ShowSelectedFish(fish);
        SetState(CasinoState.Ready);
    }

    public void CancelSelectFish()
    {
        if (state != CasinoState.Selecting) return;

        fishSelectPanel.Hide();
        SetState(selectedFish != null ? CasinoState.Ready : CasinoState.NoFish);
    }

    // ---------- Called by the game when it has a result ----------

    protected void FinishRound(CasinoRewardType rewardType, float multiplier)
    {
        if (state != CasinoState.Playing) return;

        resultText.text = GiveReward(rewardType, multiplier);
        resultPanel.SetActive(true);
        SetState(CasinoState.Result);
    }

    string GiveReward(CasinoRewardType rewardType, float multiplier)
    {
        switch (rewardType)
        {
            case CasinoRewardType.Multiplier:
                int payout = Mathf.RoundToInt(playedFishPrice * multiplier);
                playerWallet.TryAdd(payout);
                return "x" + multiplier + "! You won " + payout + "!";

            case CasinoRewardType.CasinoFish:
                if (casinoFishPool == null || casinoFishPool.Length == 0)
                    return "No casino fish set up!";

                FishData prizeFish = casinoFishPool[Random.Range(0, casinoFishPool.Length)];
                bool wasAdded = FishingManager.instance.inventory.TryAddFish(prizeFish, casinoFishVariant);

                return wasAdded
                    ? "You won a " + prizeFish.name + "!"
                    : "You won a " + prizeFish.name + "... but your inventory is full!";

            case CasinoRewardType.Nothing:
            default:
                return "Nothing this time...";
        }
    }

    // ---------- Helpers ----------

    void ResetRound()
    {
        selectedFish = null;
        ClearGame();
        fishSelectPanel.Hide();
        resultPanel.SetActive(false);
        SetState(CasinoState.NoFish);
    }

    void SetState(CasinoState newState)
    {
        state = newState;
        playButton.interactable = state == CasinoState.Ready;
        selectFishButton.interactable = state == CasinoState.NoFish || state == CasinoState.Ready;
    }
}