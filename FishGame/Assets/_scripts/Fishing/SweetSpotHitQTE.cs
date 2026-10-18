using System;
using UnityEngine;
using UnityEngine.UI;

public class SweetSpotHitQTE : MonoBehaviour, IFishingMinigame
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
    public int hitsToWin = 3;

    bool gameActive;
    bool directionRight;
    float targetBound;
    int hits;

    void Start()
    {
        inputSource = (IInputSource)inputObject;
        gameBounds = gameBackground.rect.width / 2;
        targetBound = gameBounds;
        gameUI.SetActive(false);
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

    bool InSweetSpot()
    {
        float reticleLeft = reticle.localPosition.x + reticle.rect.xMin;
        float reticleRight = reticle.localPosition.x + reticle.rect.xMax;
        float sweetSpotLeft = sweetSpot.localPosition.x + sweetSpot.rect.xMin;
        float sweetSpotRight = sweetSpot.localPosition.x + sweetSpot.rect.xMax;
        return reticleLeft < sweetSpotRight && sweetSpotLeft < reticleRight;
    }
    void RandomizeSweetSpot()
    {
        float sweetSpotWidth = UnityEngine.Random.Range(sweetSpotWidthRange.x, sweetSpotWidthRange.y);
        float sweetSpotPosition = UnityEngine.Random.Range(-gameBounds + sweetSpotWidth / 2, gameBounds - sweetSpotWidth / 2);
        sweetSpot.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, sweetSpotWidth);
        sweetSpot.localPosition = new Vector3(sweetSpotPosition, 0, 0);

    }
    // Update is called once per frame


    public void HandleFishingButtonClicked()
    {
        if (InSweetSpot())
        {
            hits++;
            AudioManager.instance.PlayOneShot(2);
            if (hits >= hitsToWin)
            {
                EndMinigame(true);
            }

            RandomizeSweetSpot();
        }
        else
        {
            EndMinigame(false);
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
