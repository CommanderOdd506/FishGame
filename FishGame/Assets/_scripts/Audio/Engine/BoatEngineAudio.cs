using UnityEngine;
using UnityEngine.Audio;

// Put this on the player root (same object as BoatController).
public class BoatEngineAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BoatController boatController;
    [Tooltip("Optional. Route through an 'Engine' mixer group so you can use snapshots later.")]
    [SerializeField] private AudioMixerGroup engineMixerGroup;

    [Header("Starting Engine")]
    [Tooltip("Leave empty for no engine (silent).")]
    [SerializeField] private EngineSoundProfile startingProfile;

    [Header("Smoothing")]
    [Tooltip("How fast the sound catches up to the boat's speed.")]
    [SerializeField] private float rampSmoothingSpeed = 2f;
    [SerializeField] private float muteFadeDuration = 0.2f;
    [SerializeField] private float profileSwapFadeDuration = 0.3f;

    private AudioSource idleSource;
    private AudioSource runningSource;

    private EngineSoundProfile currentProfile;
    private EngineSoundProfile pendingProfile;
    private bool isSwappingProfile;

    private float smoothedSpeedPercent;
    private float muteVolume = 1f;        // fades to 0 when engine audio is disabled
    private float targetMuteVolume = 1f;
    private float swapVolume = 1f;        // dips to 0 while changing engine tiers
    private bool sourcesPaused;

    public bool IsEngineAudioEnabled => targetMuteVolume > 0f;

    private void Awake()
    {
        if (boatController == null)
        {
            boatController = GetComponent<BoatController>();
        }

        idleSource = CreateLoopingSource();
        runningSource = CreateLoopingSource();

        ApplyProfile(startingProfile);
    }

    private void Update()
    {
        UpdateProfileSwap();
        UpdateMuteFade();

        if (currentProfile == null || boatController == null)
        {
            return;
        }

        // follow the boat's real speed, smoothed so it doesn't jitter
        smoothedSpeedPercent = Mathf.MoveTowards(
            smoothedSpeedPercent,
            boatController.SpeedPercent,
            rampSmoothingSpeed * Time.deltaTime);

        float rampAmount = currentProfile.speedToRampCurve.Evaluate(smoothedSpeedPercent);
        float overallVolume = muteVolume * swapVolume;

        // crossfade idle -> running
        idleSource.volume = Mathf.Lerp(currentProfile.idleVolumeAtRest, currentProfile.idleVolumeAtFullSpeed, rampAmount) * overallVolume;
        idleSource.pitch = currentProfile.idlePitch;

        // running loop gets louder and higher as speed goes up
        runningSource.volume = Mathf.Lerp(currentProfile.runningVolumeAtRest, currentProfile.runningVolumeAtFullSpeed, rampAmount) * overallVolume;
        runningSource.pitch = Mathf.Lerp(currentProfile.runningPitchAtRest, currentProfile.runningPitchAtFullSpeed, rampAmount);
    }

    // ---------- Public API ----------

    // Call from the Engine upgrade branch when the tier changes. Pass null for no engine.
    public void SetEngineProfile(EngineSoundProfile newProfile)
    {
        if (newProfile == currentProfile && !isSwappingProfile)
        {
            return;
        }

        pendingProfile = newProfile;
        isSwappingProfile = true;

        // nothing playing yet, so no need to fade out first
        if (currentProfile == null)
        {
            swapVolume = 0f;
        }
    }

    // Call with false when a UI screen opens, true when it closes.
    public void SetEngineAudioEnabled(bool isEnabled)
    {
        targetMuteVolume = isEnabled ? 1f : 0f;

        if (isEnabled && sourcesPaused)
        {
            idleSource.UnPause();
            runningSource.UnPause();
            sourcesPaused = false;
        }
    }

    // ---------- Internals ----------

    private void UpdateProfileSwap()
    {
        float swapStep = Time.unscaledDeltaTime / Mathf.Max(0.01f, profileSwapFadeDuration);

        if (isSwappingProfile)
        {
            swapVolume = Mathf.MoveTowards(swapVolume, 0f, swapStep);

            if (swapVolume <= 0f)
            {
                ApplyProfile(pendingProfile);
                isSwappingProfile = false;
            }
        }
        else
        {
            swapVolume = Mathf.MoveTowards(swapVolume, 1f, swapStep);
        }
    }

    private void UpdateMuteFade()
    {
        // unscaled so it still fades if a menu sets timeScale to 0
        float fadeStep = Time.unscaledDeltaTime / Mathf.Max(0.01f, muteFadeDuration);
        muteVolume = Mathf.MoveTowards(muteVolume, targetMuteVolume, fadeStep);

        // fully faded out -> pause so it's completely silent and costs nothing
        if (muteVolume <= 0f && targetMuteVolume <= 0f && !sourcesPaused)
        {
            idleSource.volume = 0f;
            runningSource.volume = 0f;
            idleSource.Pause();
            runningSource.Pause();
            sourcesPaused = true;
        }
    }

    private void ApplyProfile(EngineSoundProfile profile)
    {
        currentProfile = profile;

        idleSource.Stop();
        runningSource.Stop();
        idleSource.volume = 0f;
        runningSource.volume = 0f;

        if (profile == null)
        {
            return; // no engine = silent
        }

        idleSource.clip = profile.idleClip;
        runningSource.clip = profile.runningClip;

        idleSource.Play();
        runningSource.Play();

        // swapped while a menu was open -> stay paused until it closes
        if (sourcesPaused)
        {
            idleSource.Pause();
            runningSource.Pause();
        }
    }

    private AudioSource CreateLoopingSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f; // 2D, camera always follows the boat
        source.outputAudioMixerGroup = engineMixerGroup;
        source.volume = 0f;
        return source;
    }
}