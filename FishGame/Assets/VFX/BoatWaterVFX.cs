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

    [SerializeField] private float maxSplashEmission = 12f;

    [Header("Stagger")]
    [SerializeField] private float maxStartDelay = 0.3f;
    [SerializeField] private Vector2 responseSpeedRange = new Vector2(2f, 8f);


    [Header("Splash Movement")]
    [SerializeField] private float minBackwardSpeed = 5f;
    [SerializeField] private float maxBackwardSpeed = 30f;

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
        previousSpeed = boatController.CurrentSpeed;
        SetupStagger(bowSplashLeft);
        SetupStagger(bowSplashRight);
    }

    private void SetupStagger(ParticleSystem[] systems)
    {
        foreach (var ps in systems)
        {
            if (ps == null) continue;

            smoothedIntensity[ps] = 0f;
            responseSpeed[ps] = Random.Range(responseSpeedRange.x, responseSpeedRange.y);

            var main = ps.main;
            main.startDelay = Random.Range(0f, maxStartDelay);

            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.Play();
        }
    }
    private void Update()
    {
        float currentSpeed = boatController.CurrentSpeed;
        float maxSpeed = Mathf.Max(boatController.MaxSpeed, 0.01f);

        float speed01 = Mathf.Clamp01(currentSpeed / maxSpeed);

        float currentAcceleration =
            (currentSpeed - previousSpeed) /
            Mathf.Max(Time.deltaTime, 0.0001f);

        previousSpeed = currentSpeed;

        float acceleration01 =
            Mathf.Clamp01(currentAcceleration / accelerationForMaxBoost);

        float splashIntensity =
            Mathf.Clamp01(speed01 + acceleration01 * accelerationBoostStrength);

        foreach (ParticleSystem bowSplashL in bowSplashLeft)
            UpdateSplash(bowSplashL, splashIntensity);

        foreach (ParticleSystem bowSplashR in bowSplashRight)
            UpdateSplash(bowSplashR, splashIntensity);

        UpdateWake(wakeEmitter, speed01);
    }

    private void UpdateSplash(ParticleSystem particles, float targetIntensity)
    {
        if (particles == null)
            return;

        if (particles == null)
            return;

        float intensity = Mathf.Lerp(
            smoothedIntensity[particles],
            targetIntensity,
            responseSpeed[particles] * Time.deltaTime);

        smoothedIntensity[particles] = intensity;


        var main = particles.main;
        var emission = particles.emission;
        var velocity = particles.velocityOverLifetime;

        main.startSize = Mathf.Lerp(minSplashSize, maxSplashSize, intensity);

        emission.rateOverTime = Mathf.Lerp(0f, maxSplashEmission, intensity);

        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;

        // Boat mesh faces backwards, so mesh forward = boat's back
        Vector3 backwardDirection = boatController.ForwardDirection;

        float backwardSpeed =
            Mathf.Lerp(minBackwardSpeed, maxBackwardSpeed, intensity);


        velocity.x = backwardDirection.x * backwardSpeed;
        velocity.y = 0f;
        velocity.z = backwardDirection.z * backwardSpeed;
    }

    private void UpdateWake(ParticleSystem particles, float speed01)
    {
        if (particles == null)
            return;

        var emission = particles.emission;
        emission.rateOverTime = Mathf.Lerp(0f, maxWakeEmission, speed01);
    }
}