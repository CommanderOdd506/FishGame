using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BossFight : MonoBehaviour, IFishingMinigame
{
    public event Action<bool> Finished;
    public MonoBehaviour inputObject;


    public Vector2 sweetSpotWidthRange;
    private IInputSource inputSource;
    public RectTransform reticle;
    public RectTransform sweetSpot;
    public BoatAugment boatAugment;

    public RectTransform gameBackground;
    float gameBounds = 20f;
    public GameObject gameUI;
    public Button fishingButton;

    [Header("Speed")]
    public float baseGameSpeed;
    public float gameSpeedIncrease = 100;

    [Header("Boss")]
    public Slider bossHealthSlider;
    public Slider bossHealthDelaySlider;
    public int hitsToWin = 3;
    public Animator gunAnimator;
    public Animator fishAnimator;
    public GameObject muzzleFlash;
    ParticleSystem[] muzzleParticles;

    [Header("Player")]
    public Slider playerHealthSlider;
    public Slider playerHealthDelaySlider;
    public int hitsToLose = 3;

    [Header("Slider Values")]
    public float waitTime = 1.5f;
    private float drainSpeed;
    private float playerDrainSpeed;
    private const float DrainDuration = 0.5f;

    [Header("Golden Sweet Spot")]
    public RectTransform goldenSweetSpot;
    [SerializeField] private float goldenSweetSpotWidth = 40;
    [SerializeField] private float minimumGoldenDistance = 50f; // gap between golden and normal spot edges

    [Header("Screen Shake")]
    public RectTransform shakeTarget;      // parent panel of the fight UI
    public Transform cameraShakeTarget;    // the camera (child of the pivot)
    public float shakeDuration = 0.2f;
    public float uiShakeMagnitude = 15f;
    public float cameraShakeMagnitude = 0.1f;
    Coroutine shakeRoutine;
    Vector2 uiShakeOrigin;
    Vector3 cameraShakeOrigin;

    float gameSpeed;
    bool gameActive;
    float currentDelayPlayerHealth;
    float currentDelayBossHealth;
    float bossWaitTimer;
    float playerWaitTimer;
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
        muzzleParticles = muzzleFlash.GetComponentsInChildren<ParticleSystem>();

        //StartMinigame();
    }

    public void StartVisuals()
    {
        gameUI.SetActive(true);
        bossHealthSlider.value = 1;
        playerHealthSlider.value = 1;
        bossHealthDelaySlider.value = 1;
        playerHealthDelaySlider.value = 1;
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
        int currentBoat = boatAugment.CurrentBoatIndex;
        if (currentBoat == 0)
        {
            hitsToLose = 1;
        }
        else if (currentBoat == 1)
        {
            hitsToLose = 3;
        }
        else if (currentBoat == 2)
        {
            hitsToLose = 5;
        }
        else if (currentBoat == 3)
        {
            hitsToLose = 8;
        }
        reticle.localPosition = new Vector3(0, 0, 0);
        directionRight = true;
        targetBound = gameBounds;
        fishingButton.onClick.AddListener(HandleFishingButtonClicked);
        hits = 0;
        playerHits = 0;
        gameSpeed = baseGameSpeed;
        currentDelayBossHealth = hitsToWin;
        currentDelayPlayerHealth = hitsToLose;
        bossWaitTimer = 0f;
        playerWaitTimer = 0f;
        drainSpeed = 0f;
        playerDrainSpeed = 0f;
        bossHealthDelaySlider.value = 1;
        playerHealthDelaySlider.value = 1;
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
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

        if (InGoldenSweetSpot())
        {
            hits += 2;
            AudioManager.instance.PlayOneShot(2);
            bossHealthSlider.value = ((float)hitsToWin - (float)hits) / (float)hitsToWin;
            bossWaitTimer = 0;
            gameSpeed += gameSpeedIncrease * 2;
            if (hits >= hitsToWin)
            {
                fishAnimator.SetTrigger("Die");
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
            bossWaitTimer = 0;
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
            PlayMuzzleFlash();
            Shake();
            playerHealthSlider.value = ((float)hitsToLose - (float)playerHits) / (float)hitsToLose;
            playerWaitTimer = 0;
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

        int bossHealth = hitsToWin - hits;
        if (currentDelayBossHealth != bossHealth)
        {
            bossWaitTimer += Time.deltaTime;
            if (bossWaitTimer > waitTime)
            {
                if (drainSpeed == 0f)
                    drainSpeed = Mathf.Abs(currentDelayBossHealth - bossHealth) / DrainDuration;

                currentDelayBossHealth = Mathf.MoveTowards(currentDelayBossHealth, bossHealth, drainSpeed * Time.deltaTime);
                bossHealthDelaySlider.value = currentDelayBossHealth / hitsToWin;

                if (currentDelayBossHealth == bossHealth)
                {
                    bossWaitTimer = 0f;
                    drainSpeed = 0f;
                }
            }
        }

        int playerHealth = hitsToLose - playerHits;
        if (currentDelayPlayerHealth != playerHealth)
        {
            playerWaitTimer += Time.deltaTime;
            if (playerWaitTimer > waitTime)
            {
                if (playerDrainSpeed == 0f)
                    playerDrainSpeed = Mathf.Abs(currentDelayPlayerHealth - playerHealth) / DrainDuration;

                currentDelayPlayerHealth = Mathf.MoveTowards(currentDelayPlayerHealth, playerHealth, playerDrainSpeed * Time.deltaTime);
                playerHealthDelaySlider.value = currentDelayPlayerHealth / hitsToLose;

                if (currentDelayPlayerHealth == playerHealth)
                {
                    playerWaitTimer = 0f;
                    playerDrainSpeed = 0f;
                }
            }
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

    void PlayMuzzleFlash()
    {
        foreach (var p in muzzleParticles)
        {
            p.Clear();
            p.Play();
        }
    }

    void Shake()
    {
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeTarget.anchoredPosition = uiShakeOrigin;
            cameraShakeTarget.localPosition = cameraShakeOrigin;
        }
        else
        {
            uiShakeOrigin = shakeTarget.anchoredPosition;
            cameraShakeOrigin = cameraShakeTarget.localPosition;
        }
        shakeRoutine = StartCoroutine(ShakeRoutine());
    }

    System.Collections.IEnumerator ShakeRoutine()
    {
        float t = 0f;
        while (t < shakeDuration)
        {
            shakeTarget.anchoredPosition = uiShakeOrigin + UnityEngine.Random.insideUnitCircle * uiShakeMagnitude;
            cameraShakeTarget.localPosition = cameraShakeOrigin + UnityEngine.Random.insideUnitSphere * cameraShakeMagnitude;
            t += Time.deltaTime;
            yield return null;
        }
        shakeTarget.anchoredPosition = uiShakeOrigin;
        cameraShakeTarget.localPosition = cameraShakeOrigin;
        shakeRoutine = null;
    }
}