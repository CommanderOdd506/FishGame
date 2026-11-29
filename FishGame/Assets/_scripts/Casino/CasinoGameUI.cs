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

    [Header("Result Popup Extras (optional)")]
    public Image resultFishImage;          // shows the casino fish you won
    public GameObject resultCoinGroup;     // parent of the coin image + coin text
    public TextMeshProUGUI resultCoinText; // shows the coins you won

    [Header("Rewards")]
    public PlayerWallet playerWallet;
    public FishData[] casinoFishPool;
    public FishVariant casinoFishVariant = FishVariant.Normal;

    [Header("Result Sounds")]
    public int winSoundIndex = -1;   // AudioManager entry ID, -1 = no sound
    public int loseSoundIndex = -1;

    [Header("Music")]
    public AudioClip casinoMusic;
    public float musicFadeTime = 1f;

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
        if (casinoMusic != null && AudioManager.instance != null)
            AudioManager.instance.PlayMusic(casinoMusic, musicFadeTime);
        ResetRound();
    }

    public virtual void OnHide()
    {
        ResetRound();
        casinoPanel.SetActive(false);
        if (casinoMusic != null && AudioManager.instance != null)
            AudioManager.instance.ReturnToDefaultMusic(musicFadeTime);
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

        HideResultExtras();
        resultText.text = GiveReward(rewardType, multiplier);
        resultPanel.SetActive(true);
        SetState(CasinoState.Result);

        PlayResultSound(rewardType != CasinoRewardType.Nothing);
    }

    string GiveReward(CasinoRewardType rewardType, float multiplier)
    {
        switch (rewardType)
        {
            case CasinoRewardType.Multiplier:
                int payout = Mathf.RoundToInt(playedFishPrice * multiplier);
                playerWallet.TryAdd(payout);
                ShowResultCoins(payout);
                return "x" + multiplier + " Multiplier!";

            case CasinoRewardType.CasinoFish:
                if (casinoFishPool == null || casinoFishPool.Length == 0)
                    return "No casino fish!";

                FishData prizeFish = casinoFishPool[Random.Range(0, casinoFishPool.Length)];
                bool wasAdded = FishingManager.instance.inventory.TryAddFish(prizeFish, casinoFishVariant);
                ShowResultFish(prizeFish);

                return wasAdded
                    ? "You won a " + prizeFish.name + "!"
                    : "inventory is full!";

            case CasinoRewardType.Nothing:
            default:
                return "You Lose...";
        }
    }

    // ---------- Result popup extras ----------

    void ShowResultCoins(int payout)
    {
        if (resultCoinText != null)
        {
            resultCoinText.text = "+" + payout;
            resultCoinText.gameObject.SetActive(true);
        }
        if (resultCoinGroup != null) resultCoinGroup.SetActive(true);
    }

    void ShowResultFish(FishData prizeFish)
    {
        if (resultFishImage == null) return;

        resultFishImage.sprite = prizeFish.image;
        resultFishImage.gameObject.SetActive(true);
    }

    void HideResultExtras()
    {
        if (resultCoinGroup != null) resultCoinGroup.SetActive(false);
        if (resultCoinText != null) resultCoinText.gameObject.SetActive(false);
        if (resultFishImage != null) resultFishImage.gameObject.SetActive(false);
    }

    // ---------- Helpers ----------

    void PlayResultSound(bool won)
    {
        int soundIndex = won ? winSoundIndex : loseSoundIndex;
        if (soundIndex >= 0 && AudioManager.instance != null)
            AudioManager.instance.PlayOneShot(soundIndex);
    }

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