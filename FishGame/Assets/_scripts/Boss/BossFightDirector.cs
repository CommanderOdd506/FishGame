using System.Collections;
using UnityEngine;

public class BossFightDirector : MonoBehaviour
{
    public BossFight bossFightMinigame;
    public BoatController boatController;
    public CameraOrbit cameraOrbit;
    public GameObject windStreaks;
    public float travelTime = 15;
    public float loseTime = 5;
    public float fadeDuration = 2;
    public float audioScheduleLeadTime = 0.1f;
    public Transform caveExterior;
    public Transform caveInterior;

    public GameObject caveCamera;
    public Animator boatAnimator;
    public CanvasGroup fadeGroup;
    public AudioSource normalMusic;
    public AudioSource bossIntroMusic;
    public AudioSource bossLoopMusic;
    public AudioClip bossIntroClip;
    public AudioClip bossLoopClip;

    public GameObject[] togglingObjects;
    public Animator[] animators;

    float startingMusicVolume;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartBossSequence();
    }

    // Update is called once per frame
    [ContextMenu("Start Boss Fight")]
    public void StartBossSequence()
    {

        StartCoroutine(BossStartCoroutine());

    }

    public void StopBossSequence()
    {

        foreach (GameObject go in togglingObjects)
        {
            go.SetActive(true);
        }
        foreach (Animator anim in animators)
        {
            anim.SetTrigger("Stop");
        }
        boatController.StopBossFight();
        cameraOrbit.enabled = true;
        windStreaks.SetActive(true);
        caveCamera.SetActive(false);
        Rigidbody rb = boatController.gameObject.GetComponent<Rigidbody>();
        boatController.TeleportTo(caveExterior);
    }

    public void HandleOutcome(bool won)
    {
        if (won)
        {
            StartCoroutine(BossWinCoroutine());
        }
        else
        {
            StartCoroutine(BossLoseCoroutine());
            boatAnimator.SetTrigger("Die");
        }
        bossFightMinigame.Finished -= HandleOutcome;
    }

    private IEnumerator BossStartCoroutine()
    {
        startingMusicVolume = normalMusic.volume;
        StartCoroutine(FadeAudioVolume(normalMusic, 0, fadeDuration));
        yield return FadeToAlpha(1, fadeDuration);
        yield return new WaitForSeconds(1);
        StartCoroutine(FadeToAlpha(0, fadeDuration));
        StartCoroutine(FadeAudioIn(bossIntroMusic, 0.5f, fadeDuration));
        foreach (GameObject go in togglingObjects)
        {
            go.SetActive(false);
        }

        boatController.StartBossFight();
        cameraOrbit.FaceDirection(caveInterior.forward, 30f, 210f);
        cameraOrbit.enabled = false;
        bossFightMinigame.StartVisuals();
        windStreaks.SetActive(false);
        QueueSeamless(bossIntroMusic, bossLoopMusic, bossIntroClip, bossLoopClip);
        bossLoopMusic.volume = 0.5f;
        caveCamera.SetActive(true);
        foreach (Animator anim in animators)
        {
            anim.SetTrigger("Start");
        }
        boatController.TeleportTo(caveInterior);
        yield return new WaitForSeconds(travelTime);
        bossFightMinigame.StartMinigame();
        bossFightMinigame.Finished += HandleOutcome;
    }

    private IEnumerator BossLoseCoroutine()
    {
        yield return new WaitForSeconds(loseTime);
        yield return FadeToAlpha(1, fadeDuration);
        boatAnimator.SetTrigger("Revive");
        yield return new WaitForSeconds(1);
        StartCoroutine(FadeToAlpha(0, fadeDuration));
        StartCoroutine(FadeAudioOut(bossLoopMusic, fadeDuration));
        StartCoroutine(FadeAudioVolume(normalMusic, 0.5f, fadeDuration));
        StopBossSequence();
    }

    private IEnumerator BossWinCoroutine()
    {
        yield return new WaitForSeconds(loseTime);

        yield return FadeToAlpha(1, fadeDuration);
        yield return new WaitForSeconds(1);
        StartCoroutine(FadeToAlpha(0, fadeDuration));
        StartCoroutine(FadeAudioOut(bossLoopMusic, fadeDuration));
        StartCoroutine(FadeAudioVolume(normalMusic, 0.5f, fadeDuration));
        UIManager.Instance.ShowScreen(10);
        StopBossSequence();
    }

    public IEnumerator FadeToAlpha(float targetAlpha, float fadeDuration)
    {
        float startAlpha = fadeGroup.alpha;
        float elapsedTime = 0f;
        fadeGroup.blocksRaycasts = true;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            fadeGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / fadeDuration);
            yield return null;
        }

        fadeGroup.alpha = targetAlpha;
        fadeGroup.blocksRaycasts = targetAlpha > 0f;
    }

    public IEnumerator FadeAudioVolume(AudioSource audioSource, float targetVolume, float fadeDuration)
    {
        float startVolume = audioSource.volume;
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsedTime / fadeDuration);
            yield return null;
        }

        audioSource.volume = targetVolume;
    }

    public IEnumerator FadeAudioIn(AudioSource audioSource, float targetVolume, float fadeDuration)
    {
        audioSource.volume = 0f;
        audioSource.Play();
        yield return FadeAudioVolume(audioSource, targetVolume, fadeDuration);
    }

    public IEnumerator FadeAudioOut(AudioSource audioSource, float fadeDuration)
    {
        yield return FadeAudioVolume(audioSource, 0f, fadeDuration);
        audioSource.Stop();
    }

    public void QueueSeamless(AudioSource introSource, AudioSource loopSource, AudioClip introClip, AudioClip loopClip)
    {
        introClip.LoadAudioData();
        loopClip.LoadAudioData();

        double startTime = AudioSettings.dspTime + audioScheduleLeadTime;
        double introLength = (double)introClip.samples / introClip.frequency;

        introSource.clip = introClip;
        introSource.loop = false;
        introSource.PlayScheduled(startTime);

        loopSource.clip = loopClip;
        loopSource.loop = true;
        loopSource.PlayScheduled(startTime + introLength);
    }
}
