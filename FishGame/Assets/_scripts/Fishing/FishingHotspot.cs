using UnityEngine;
using UnityEngine.UI;

public class FishingHotspot : MonoBehaviour
{
    public Renderer myRenderer;
    public FishData[] fish;

    [Header("Timing")]
    public float activeDuration = 60f;
    public float inactiveDuration = 30f;
    public float durationVariance = 10f; // +/- seconds added to each cycle so they drift apart

    [Header("Radar Timer")]
    public Slider timerSlider;

    // Seconds left before this hotspot switches state - the radar reads this
    public float TimeRemaining => timeRemaining;
    public bool IsActive => gameObject.activeSelf;

    private float timeRemaining;
    private float currentStateDuration; // full length of the current on/off period, for the slider's max
    private float timerShowTimeLeft;
    private bool playerInside;

    private void OnEnable()
    {
        myRenderer.material.color = Color.red;
        timerSlider.gameObject.SetActive(false);
        timerShowTimeLeft = 0f;
    }

    // Called by HotspotManager once at the start - picks a random point in the
    // on/off cycle so hotspots are already mixed up from the first second
    public void RandomizeStart()
    {
        float fullCycleLength = activeDuration + inactiveDuration;
        float randomPointInCycle = Random.Range(0f, fullCycleLength);

        if (randomPointInCycle < activeDuration)
        {
            timeRemaining = activeDuration - randomPointInCycle;
            currentStateDuration = activeDuration;
        }
        else
        {
            timeRemaining = fullCycleLength - randomPointInCycle;
            currentStateDuration = inactiveDuration;
            gameObject.SetActive(false);
        }
    }

    // Called by HotspotManager every frame, because this object's
    // own Update stops running while it is turned off
    public void TickTimer(float deltaTime)
    {
        timeRemaining -= deltaTime;

        if (timerShowTimeLeft > 0f)
        {
            timerShowTimeLeft -= deltaTime;
            timerSlider.value = timeRemaining;

            if (timerShowTimeLeft <= 0f)
                timerSlider.gameObject.SetActive(false);
        }

        if (timeRemaining > 0f)
            return;

        if (IsActive)
        {
            timeRemaining = inactiveDuration + Random.Range(-durationVariance, durationVariance);
            currentStateDuration = timeRemaining;
            gameObject.SetActive(false);
        }
        else
        {
            timeRemaining = activeDuration + Random.Range(-durationVariance, durationVariance);
            currentStateDuration = timeRemaining;
            gameObject.SetActive(true);
        }
    }

    // Called by RadarAugment when the pulse hits this hotspot
    public void ShowTimer(float showDuration)
    {
        timerShowTimeLeft = showDuration;
        timerSlider.maxValue = currentStateDuration;
        timerSlider.value = timeRemaining;
        timerSlider.gameObject.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerInside = true;
            FishingManager.instance.SetHotspot(true, this);
            myRenderer.material.color = Color.green;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerInside = false;
            FishingManager.instance.SetHotspot(false, this);
            myRenderer.material.color = Color.red;
        }
    }

    private void OnDisable()
    {
        // OnTriggerExit doesn't fire when the object is turned off,
        // so tell the FishingManager the player left
        if (playerInside && FishingManager.instance != null)
        {
            FishingManager.instance.SetHotspot(false, this);
        }

        playerInside = false;
    }
}