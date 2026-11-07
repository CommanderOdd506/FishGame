using System.Collections;
using UnityEngine;

public class BossFightDirector : MonoBehaviour
{
    public BossFight bossFightMinigame;
    public BoatController boatController;
    public CameraOrbit cameraOrbit;
    public GameObject windStreaks;
    public float travelTime = 15;
    public Transform caveExterior;
    public Transform caveInterior;

    public GameObject caveCamera;

    public GameObject[] togglingObjects;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartBossSequence();
    }

    // Update is called once per frame
    public void StartBossSequence()
    {
        foreach (GameObject go in togglingObjects)
        {
            go.SetActive(false);
        }
        boatController.StartBossFight();
        cameraOrbit.enabled = false;
        bossFightMinigame.StartVisuals();
        windStreaks.SetActive(false);
        caveCamera.SetActive(true);
        Rigidbody rb = boatController.gameObject.GetComponent<Rigidbody>();
        rb.isKinematic = true;
        boatController.enabled = false;
        boatController.transform.position = caveInterior.position;
        boatController.transform.rotation = caveInterior.rotation;
        rb.isKinematic = false;
        boatController.enabled = true;
        StartCoroutine(BossStartCoroutine());
    }

    public void StopBossSequence()
    {
        foreach (GameObject go in togglingObjects)
        {
            go.SetActive(true);
        }
        boatController.StopBossFight();
        cameraOrbit.enabled = true;
        windStreaks.SetActive(true);
        caveCamera.SetActive(false);
        Rigidbody rb = boatController.gameObject.GetComponent<Rigidbody>();
        rb.isKinematic = true;
        boatController.enabled = false;
        boatController.transform.position = caveExterior.position;
        boatController.transform.rotation = caveExterior.rotation;
        rb.isKinematic = false;
        boatController.enabled = true;
    }

    public void HandleOutcome(bool won)
    {
        if (won)
        {
            StopBossSequence();
        }
        else
        {
            StopBossSequence();
        }
        bossFightMinigame.Finished -= HandleOutcome;
    }

    private IEnumerator BossStartCoroutine()
    {
        yield return new WaitForSeconds(travelTime);
        bossFightMinigame.StartMinigame();
        bossFightMinigame.Finished += HandleOutcome;
    }
}
