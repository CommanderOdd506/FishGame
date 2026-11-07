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
    public Transform caveExterior;
    public Transform caveInterior;

    public GameObject caveCamera;
    public Animator boatAnimator;

    public GameObject[] togglingObjects;
    public Animator[] animators;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //StartBossSequence();
    }

    // Update is called once per frame
    [ContextMenu("Start Boss Fight")]
    public void StartBossSequence()
    {
        foreach (GameObject go in togglingObjects)
        {
            go.SetActive(false);
        }

        boatController.StartBossFight();
        cameraOrbit.FaceDirection(caveInterior.forward, 30f, 210f);
        cameraOrbit.enabled = false;
        bossFightMinigame.StartVisuals();
        windStreaks.SetActive(false);
        caveCamera.SetActive(true);
        foreach (Animator anim in animators)
        {
            anim.SetTrigger("Start");
        }
        boatController.TeleportTo(caveInterior);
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
        yield return new WaitForSeconds(travelTime);
        bossFightMinigame.StartMinigame();
        bossFightMinigame.Finished += HandleOutcome;
    }

    private IEnumerator BossLoseCoroutine()
    {
        yield return new WaitForSeconds(loseTime);
        boatAnimator.SetTrigger("Revive");
        StopBossSequence();
    }

    private IEnumerator BossWinCoroutine()
    {
        yield return new WaitForSeconds(loseTime);
        StopBossSequence();
    }
}
