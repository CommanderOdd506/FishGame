using System;
using UnityEngine;
using UnityEngine.UI;

public class BossFight : MonoBehaviour, IFishingMinigame
{
    public event Action<bool> Finished;
    public MonoBehaviour inputObject;

    public float gameSpeed;
    public Vector2 sweetSpotWidthRange;
    private IInputSource inputSource;
    public RectTransform reticle;
    public RectTransform sweetSpot;

    public RectTransform gameBackground;
    float gameBounds = 20f;
    public GameObject gameUI;
    public Button fishingButton;


    [Header("Boss")]
    public Slider bossHealthSlider;
    public int hitsToWin = 3;

    [Header("Player")]
    public Slider playerHealthSlider;
    public int hitsToLose = 3;

    [Header("Golden Sweet Spot")]
    public RectTransform goldenSweetSpot;
    [SerializeField] private float goldenSweetSpotWidth = 40;
    [SerializeField] private float minimumGoldenDistance = 50f; // gap between golden and normal spot edges

    bool gameActive;
    bool directionRight;
    float targetBound;
    int hits;
    int playerHits;

    void Start()
    {
        inputSource = (IInputSource)inputObject;
        gameBounds = gameBackground.rect.width / 2;
        targetBound = gameBounds;
        gameUI.SetActive(false);
        StartMinigame();
    }


    public void StartMinigame()
    {
        gameActive = true;
        RandomizeSweetSpot();
        gameUI.SetActive(true);
        reticle.localPosition = new Vector3(0, 0, 0);
        directionRight = true;
        targetBound = gameBounds;
        fishingButton.onClick.AddListener(HandleFishingButtonClicked);
        hits = 0;
        playerHits = 0;
    }

    void StopMinigame()
    {
        gameActive = false;
        gameUI.SetActive(false);
        fishingButton.onClick.RemoveListener(HandleFishingButtonClicked);

    }

    void EndMinigame(bool conclusion)
    {
        Finished?.Invoke(conclusion);
        StopMinigame();

    }

    public void Abort()
    {
        EndMinigame(false);
    }

    public void SetGoldenWidth(float width)
    {
        goldenSweetSpotWidth = width;
    }

    public void SetGoldenSweetSpotActive(bool active)
    {
        goldenSweetSpot.gameObject.SetActive(active);
    }
    bool InSweetSpot()
    {
        float reticleLeft = reticle.localPosition.x + reticle.rect.xMin;
        float reticleRight = reticle.localPosition.x + reticle.rect.xMax;
        float sweetSpotLeft = sweetSpot.localPosition.x + sweetSpot.rect.xMin;
        float sweetSpotRight = sweetSpot.localPosition.x + sweetSpot.rect.xMax;
        return reticleLeft < sweetSpotRight && sweetSpotLeft < reticleRight;
    }

    bool InGoldenSweetSpot()
    {
        // hidden golden spot can't be hit
        if (!goldenSweetSpot.gameObject.activeSelf) return false;

        float reticleLeft = reticle.localPosition.x + reticle.rect.xMin;
        float reticleRight = reticle.localPosition.x + reticle.rect.xMax;
        float sweetSpotLeft = goldenSweetSpot.localPosition.x + goldenSweetSpot.rect.xMin;
        float sweetSpotRight = goldenSweetSpot.localPosition.x + goldenSweetSpot.rect.xMax;
        return reticleLeft < sweetSpotRight && sweetSpotLeft < reticleRight;
    }

    void RandomizeSweetSpot()
    {
        float sweetSpotWidth = UnityEngine.Random.Range(sweetSpotWidthRange.x, sweetSpotWidthRange.y);
        float sweetSpotPosition = UnityEngine.Random.Range(-gameBounds + sweetSpotWidth / 2, gameBounds - sweetSpotWidth / 2);
        sweetSpot.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, sweetSpotWidth);
        sweetSpot.localPosition = new Vector3(sweetSpotPosition, 0, 0);

        PlaceGoldenSweetSpot(sweetSpotPosition, sweetSpotWidth);
    }

    void PlaceGoldenSweetSpot(float sweetSpotPosition, float sweetSpotWidth)
    {
        float halfGoldenWidth = goldenSweetSpotWidth / 2;
        float sweetSpotLeftEdge = sweetSpotPosition - sweetSpotWidth / 2;
        float sweetSpotRightEdge = sweetSpotPosition + sweetSpotWidth / 2;

        // area to the left of the normal sweet spot
        float leftAreaStart = -gameBounds + halfGoldenWidth;
        float leftAreaEnd = sweetSpotLeftEdge - minimumGoldenDistance - halfGoldenWidth;
        float leftAreaSize = Mathf.Max(0f, leftAreaEnd - leftAreaStart);

        // area to the right of the normal sweet spot
        float rightAreaStart = sweetSpotRightEdge + minimumGoldenDistance + halfGoldenWidth;
        float rightAreaEnd = gameBounds - halfGoldenWidth;
        float rightAreaSize = Mathf.Max(0f, rightAreaEnd - rightAreaStart);

        float totalAreaSize = leftAreaSize + rightAreaSize;

        /*
        // no room on either side, skip the golden spot this round
        if (totalAreaSize <= 0f)
        {
            goldenSweetSpot.gameObject.SetActive(false);
            return;
        }

        goldenSweetSpot.gameObject.SetActive(true);
        */
        // pick a spot across both areas so bigger areas get picked more often
        float randomPoint = UnityEngine.Random.Range(0f, totalAreaSize);
        float goldenSweetSpotPosition;

        if (randomPoint < leftAreaSize)
        {
            goldenSweetSpotPosition = leftAreaStart + randomPoint;
        }
        else
        {
            goldenSweetSpotPosition = rightAreaStart + (randomPoint - leftAreaSize);
        }

        goldenSweetSpot.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, goldenSweetSpotWidth);
        goldenSweetSpot.localPosition = new Vector3(goldenSweetSpotPosition, 0, 0);
    }


    public void HandleFishingButtonClicked()
    {
        if (InGoldenSweetSpot())
        {
            AudioManager.instance.PlayOneShot(2);
            EndMinigame(true);
            return;
        }

        if (InSweetSpot())
        {
            hits++;
            AudioManager.instance.PlayOneShot(2);
            bossHealthSlider.value = ((float)hitsToWin - (float)hits) / (float)hitsToWin;
            gameSpeed += 100;
            if (hits >= hitsToWin)
            {
                EndMinigame(true);
                return;
            }

            RandomizeSweetSpot();
        }
        else
        {
            playerHits++;
            playerHealthSlider.value = ((float)hitsToLose - (float)playerHits) / (float)hitsToLose;
            if (playerHits >= hitsToLose) 
            {

                EndMinigame(false);
            }

        }
    }

    void Update()
    {
        if (!gameActive) return;

        InputState input = inputSource.ReadInput();


        if (input.Interact)
        {
            HandleFishingButtonClicked();
        }

        if (reticle.localPosition.x >= gameBounds || reticle.localPosition.x <= -gameBounds)
        {
            directionRight = !directionRight;
            targetBound = targetBound * -1;
        }

        reticle.localPosition = new Vector3(Mathf.MoveTowards(reticle.localPosition.x, targetBound, gameSpeed * Time.deltaTime), 0, 0);

    }
}