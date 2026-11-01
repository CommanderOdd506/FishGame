using System.Collections.Generic;
using UnityEngine;

public class BoatWaterVFX : MonoBehaviour
{
    [Header("Boat")]
    [SerializeField] private BoatController boatController;

    [Header("Bow Splash")]
    [SerializeField] private ParticleSystem[] bowSplashLeft;
    [SerializeField] private ParticleSystem[] bowSplashRight;

    [SerializeField] private float minSplashSize = 20f;
    [SerializeField] private float maxSplashSize = 55f;

    [SerializeField] private float maxSplashEmission = 24f;

    [Header("Stagger")]
    [SerializeField] private float maxStartDelay = 0.3f;
    [SerializeField] private Vector2 responseSpeedRange = new Vector2(2f, 8f);


    [Header("Splash Movement")]
    [Tooltip("Fixed initial particle speed in world units per second. Independent of boat speed.")]
    [SerializeField, Min(0f)] private float splashSlideSpeed = 0.75f;
    [Tooltip("How quickly the slide slows. Higher values stop it sooner; zero keeps it constant.")]
    [SerializeField, Min(0f)] private float splashSlideDrag = 2f;
    [Tooltip("Optional. Assign the Rigidbody that actually moves the boat. Auto-detected when possible.")]
    [SerializeField] private Rigidbody boatBody;
    [Tooltip("Optional fallback when the boat has no Rigidbody. Assign the Transform that actually translates.")]
    [SerializeField] private Transform movementSource;
    [SerializeField, Min(0f)] private float movementThreshold = 0.02f;

    private sealed class SlideState
    {
        public ParticleSystem.Particle[] buffer;
        public Dictionary<uint, SlideParticle> previous = new();
        public Dictionary<uint, SlideParticle> current = new();
    }

    private struct SlideParticle
    {
        public Vector3 initialVelocity;
        public float remainingLifetime;
        public float drag;
    }

    private readonly Dictionary<ParticleSystem, SlideState> slideStates = new();
    private Vector3 previousBoatPosition;

    [Header("Wake")]
    [SerializeField] private ParticleSystem wakeEmitter;
    [SerializeField] private float maxWakeEmission = 15f;

    [Header("Acceleration Boost")]
    [SerializeField] private float accelerationBoostStrength = 0.25f;
    [SerializeField] private float accelerationForMaxBoost = 10f;

    private readonly Dictionary<ParticleSystem, float> smoothedIntensity = new();
    private readonly Dictionary<ParticleSystem, float> responseSpeed = new();

    private float previousSpeed;

    private void Start()
    {
        if (boatController == null)
        {
            Debug.LogError("BoatWaterVFX: assign Boat Controller in the Inspector.", this);
            enabled = false;
            return;
        }

        if (movementSource == null)
            movementSource = boatController.transform;
        if (boatBody == null)
            boatBody = boatController.GetComponentInParent<Rigidbody>();

        previousBoatPosition = movementSource.position;
        previousSpeed = Mathf.Abs(boatController.CurrentSpeed);
        SetupStagger(bowSplashLeft);
        SetupStagger(bowSplashRight);
    }

    private void SetupStagger(ParticleSystem[] systems)
    {
        if (systems == null) return;
        foreach (var ps in systems)
        {
            if (ps == null || slideStates.ContainsKey(ps)) continue;
            slideStates[ps] = new SlideState();

            smoothedIntensity[ps] = 0f;
            responseSpeed[ps] = Random.Range(responseSpeedRange.x, responseSpeedRange.y);

            var main = ps.main;
            // Stop before changing simulation space. Do not alter renderer/rotation settings.
            ps.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startSpeed = 0f;
            main.startDelay = Random.Range(0f, maxStartDelay);

            var velocity = ps.velocityOverLifetime;
            velocity.enabled = false;
            var inherit = ps.inheritVelocity;
            inherit.enabled = false;
            ps.Play(false);
        }
    }
    private void Update()
    {
        float currentSpeed = Mathf.Abs(boatController.CurrentSpeed);
        float maxSpeed = Mathf.Max(boatController.MaxSpeed, 0.01f);

        float speed01 = Mathf.Clamp01(currentSpeed / maxSpeed);

        float currentAcceleration =
            (currentSpeed - previousSpeed) /
            Mathf.Max(Time.deltaTime, 0.0001f);

        previousSpeed = currentSpeed;

        float acceleration01 =
            Mathf.Clamp01(currentAcceleration / Mathf.Max(accelerationForMaxBoost, 0.0001f));

        float splashIntensity =
            Mathf.Clamp01(speed01 + acceleration01 * accelerationBoostStrength);

        foreach (var entry in slideStates)
            UpdateSplash(entry.Key, splashIntensity);

        UpdateWake(wakeEmitter, speed01);
    }

    private void UpdateSplash(ParticleSystem particles, float targetIntensity)
    {
        if (particles == null)
            return;

        float intensity = Mathf.Lerp(
            smoothedIntensity[particles],
            targetIntensity,
            responseSpeed[particles] * Time.deltaTime);

        smoothedIntensity[particles] = intensity;


        var main = particles.main;
        var emission = particles.emission;

        main.startSize = Mathf.Lerp(minSplashSize, maxSplashSize, intensity);

        emission.rateOverTime = Mathf.Lerp(0f, maxSplashEmission, intensity);

    }

    private void LateUpdate()
    {
        Vector3 position = movementSource.position;
        Vector3 motion = boatBody != null
            ? boatBody.linearVelocity
            : (position - previousBoatPosition) / Mathf.Max(Time.deltaTime, 0.0001f);
        previousBoatPosition = position;
        motion.y = 0f;

        // Only direction comes from boat movement, never the strength of the push.
        // Actual motion handles forward and reverse without assuming controller speed signs.
        Vector3 launchVelocity = motion.sqrMagnitude > movementThreshold * movementThreshold
            ? motion.normalized * splashSlideSpeed
            : Vector3.zero;

        foreach (var entry in slideStates)
            UpdateParticleSlide(entry.Key, entry.Value, launchVelocity);
    }

    private void UpdateParticleSlide(ParticleSystem ps, SlideState state, Vector3 launchVelocity)
    {
        if (ps == null) return;

        int capacity = Mathf.Max(1, ps.main.maxParticles);
        if (state.buffer == null || state.buffer.Length < capacity)
            state.buffer = new ParticleSystem.Particle[capacity];

        int count = ps.GetParticles(state.buffer);
        state.current.Clear();

        for (int i = 0; i < count; i++)
        {
            var particle = state.buffer[i];
            uint seed = particle.randomSeed;

            // Capture a new particle's launch direction once. Particle indices can reorder.
            if (!state.previous.TryGetValue(seed, out SlideParticle slide) ||
                particle.remainingLifetime > slide.remainingLifetime + 0.0001f)
            {
                slide.initialVelocity = launchVelocity;
                slide.drag = Mathf.Max(0f, splashSlideDrag);
            }

            float age = Mathf.Max(0f, particle.startLifetime - particle.remainingLifetime);
            particle.velocity = slide.initialVelocity * Mathf.Exp(-slide.drag * age);
            state.buffer[i] = particle;

            slide.remainingLifetime = particle.remainingLifetime;
            state.current[seed] = slide;
        }

        ps.SetParticles(state.buffer, count);
        var swap = state.previous;
        state.previous = state.current;
        state.current = swap;
    }

    private void UpdateWake(ParticleSystem particles, float speed01)
    {
        if (particles == null)
            return;

        var emission = particles.emission;
        emission.rateOverTime = Mathf.Lerp(0f, maxWakeEmission, speed01);
    }
}