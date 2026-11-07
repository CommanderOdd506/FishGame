using System;
using UnityEngine;
using UnityEngine.UI;

public class BossFight : MonoBehaviour, IFishingMinigame
{
    public event Action<bool> Finished;
    public MonoBehaviour inputObject;


    public Vector2 sweetSpotWidthRange;
    private IInputSource inputSource;
    public RectTransform reticle;
    public RectTransform sweetSpot;

    public RectTransform gameBackground;
    float gameBounds = 20f;
    public GameObject gameUI;
    public Button fishingButton;

    [Header("Speed")]
    public float baseGameSpeed;
    public float gameSpeedIncrease = 100;

    [Header("Boss")]
    public Slider bossHealthSlider;
    public int hitsToWin = 3;
    public Animator gunAnimator;
    public Animator fishAnimator;

    [Header("Player")]
    public Slider playerHealthSlider;
    public int hitsToLose = 3;

    [Header("Golden Sweet Spot")]
    public RectTransform goldenSweetSpot;
    [SerializeField] private float goldenSweetSpotWidth = 40;
    [SerializeField] private float minimumGoldenDistance = 50f; // gap between golden and normal spot edges

    float gameSpeed;
    bool gameActive;
    bool directionRight;
    float targetBound;
    bool sweetSpotDirectionRight;
    bool goldenDirectionRight;
    int hits;
    int playerHits;

    void Awake()
    {
        gameUI.SetActive(false);
    }

    void Start()
    {

        inputSource = (IInputSource)inputObject;
        gameBounds = gameBackground.rect.width / 2;
        targetBound = gameBounds;

        sweetSpot.gameObject.SetActive(false);
        goldenSweetSpot.gameObject.SetActive(false);

        //StartMinigame();
    }

    public void StartVisuals()
    {
        gameUI.SetActive(true);
        bossHealthSlider.value = 1;
        playerHealthSlider.value = 1;
    }

    [ContextMenu("Start Boss Fight")]
    public void StartMinigame()
    {
        sweetSpot.gameObject.SetActive(true);
        goldenSweetSpot.gameObject.SetActive(true);
        gameActive = true;

        RandomizeSweetSpot();
        RandomizeGoldenSweetSpot();
        gameUI.SetActive(true);
        reticle.localPosition = new Vector3(0, 0, 0);
        directionRight = true;
        targetBound = gameBounds;
        fishingButton.onClick.AddListener(HandleFishingButtonClicked);
        hits = 0;
        playerHits = 0;
        gameSpeed = baseGameSpeed;

    }

    void StopMinigame()
    {
        gameActive = false;
        gameUI.SetActive(false);
        fishingButton.onClick.RemoveListener(HandleFishingButtonClicked);
        sweetSpot.gameObject.SetActive(false);
        goldenSweetSpot.gameObject.SetActive(false);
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
        PlaceSpotAvoiding(sweetSpot, sweetSpotWidth, goldenSweetSpot);

        bool reticleMovingRight = targetBound > 0;
        sweetSpotDirectionRight = !reticleMovingRight;
    }

    void RandomizeGoldenSweetSpot()
    {
        PlaceSpotAvoiding(goldenSweetSpot, goldenSweetSpotWidth, sweetSpot);
        goldenDirectionRight = !(targetBound > 0); // opposite of reticle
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
    void PlaceSpotAvoiding(RectTransform spotToPlace, float spotWidth, RectTransform spotToAvoid)
    {
        float halfSpotWidth = spotWidth / 2;
        float fullRangeStart = -gameBounds + halfSpotWidth;
        float fullRangeEnd = gameBounds - halfSpotWidth;
        float spotPosition;

        // nothing to avoid, place anywhere
        if (!spotToAvoid.gameObject.activeSelf)
        {
            spotPosition = UnityEngine.Random.Range(fullRangeStart, fullRangeEnd);
        }
        else
        {
            float avoidCenter = spotToAvoid.localPosition.x;
            float avoidHalfWidth = spotToAvoid.rect.width / 2;
            float avoidLeftEdge = avoidCenter - avoidHalfWidth;
            float avoidRightEdge = avoidCenter + avoidHalfWidth;

            // area to the left of the spot we're avoiding
            float leftAreaStart = fullRangeStart;
            float leftAreaEnd = avoidLeftEdge - minimumGoldenDistance - halfSpotWidth;
            float leftAreaSize = Mathf.Max(0f, leftAreaEnd - leftAreaStart);

            // area to the right of the spot we're avoiding
            float rightAreaStart = avoidRightEdge + minimumGoldenDistance + halfSpotWidth;
            float rightAreaEnd = fullRangeEnd;
            float rightAreaSize = Mathf.Max(0f, rightAreaEnd - rightAreaStart);

            float totalAreaSize = leftAreaSize + rightAreaSize;

            if (totalAreaSize <= 0f)
            {
                // no room on either side, fall back to anywhere
                spotPosition = UnityEngine.Random.Range(fullRangeStart, fullRangeEnd);
            }
            else
            {
                // pick across both areas so bigger areas get picked more often
                float randomPoint = UnityEngine.Random.Range(0f, totalAreaSize);

                if (randomPoint < leftAreaSize)
                    spotPosition = leftAreaStart + randomPoint;
                else
                    spotPosition = rightAreaStart + (randomPoint - leftAreaSize);
            }
        }

        spotToPlace.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, spotWidth);
        spotToPlace.localPosition = new Vector3(spotPosition, 0, 0);
    }

    public void HandleFishingButtonClicked()
    {
        if (InGoldenSweetSpot())
        {
            hits += 3;
            AudioManager.instance.PlayOneShot(2);
            bossHealthSlider.value = ((float)hitsToWin - (float)hits) / (float)hitsToWin;
            gameSpeed += gameSpeedIncrease;
            if (hits >= hitsToWin)
            {
                EndMinigame(true);
                return;
            }

            RandomizeGoldenSweetSpot();
            return;
        }

        if (InSweetSpot())
        {
            hits++;
            AudioManager.instance.PlayOneShot(2);
            bossHealthSlider.value = ((float)hitsToWin - (float)hits) / (float)hitsToWin;
            gameSpeed += gameSpeedIncrease;
            if (hits >= hitsToWin)
            {
                fishAnimator.SetTrigger("Die");
                EndMinigame(true);
                return;
            }

            RandomizeSweetSpot();
        }
        else
        {
            playerHits++;
            AudioManager.instance.PlayOneShot(6);
            gunAnimator.SetTrigger("Shoot");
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

        if (hits >= hitsToWin / 2)
        {
            MoveSpot(sweetSpot, ref sweetSpotDirectionRight);
            if (goldenSweetSpot.gameObject.activeSelf)
                MoveSpot(goldenSweetSpot, ref goldenDirectionRight);
        }


        if (reticle.localPosition.x >= gameBounds || reticle.localPosition.x <= -gameBounds)
        {
            directionRight = !directionRight;
            targetBound = targetBound * -1;
        }

        reticle.localPosition = new Vector3(Mathf.MoveTowards(reticle.localPosition.x, targetBound, gameSpeed * Time.deltaTime), 0, 0);

    }

    void MoveSpot(RectTransform spot, ref bool movingRight)
    {
        float limit = gameBounds - spot.rect.width / 2;
        float x = spot.localPosition.x;

        if (movingRight && x >= limit) movingRight = false;
        else if (!movingRight && x <= -limit) movingRight = true;

        float target = movingRight ? limit : -limit;
        spot.localPosition = new Vector3(
            Mathf.MoveTowards(x, target, gameSpeed / 2 * Time.deltaTime), 0, 0);
    }
}