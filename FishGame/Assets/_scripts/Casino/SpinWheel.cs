using System;
using UnityEngine;

// Put this on the 3D wheel. The wheel spins around its LOCAL Z axis (blue arrow).
// Pegs between segments should be child colliders of this object so they hit the ticker.
[RequireComponent(typeof(Rigidbody))]
public class SpinWheel : MonoBehaviour
{
    [Header("Segments (in order, starting at the pointer)")]
    public CasinoReward[] segments;

    [Header("Spin Feel")]
    public int minFullSpins = 2;
    public int maxFullSpins = 4;
    public float spinDuration = 5f;

    // Small pull back before the spin, like someone grabbing the wheel
    public float windUpAngle = 12f;
    public float windUpDuration = 0.3f;

    // 1 or -1. Flip if it spins the wrong way.
    public float spinDirection = 1f;

    [Header("Lining Up Segments With The Pointer")]
    // Degrees to shift where segment 0 starts. If the pointer is in the MIDDLE
    // of segment 0 at rest, set this to half a segment (360 / count / 2).
    public float pointerAngleOffset = 0f;
    // Tick this if results come out in the opposite order around the wheel
    public bool reverseSegmentOrder = false;
    public bool IsSpinning => isSpinning;
    public event Action<CasinoReward> SpinFinished;

    private Rigidbody body;
    private Quaternion startRotation;
    private float currentAngle;
    private bool isSpinning;
    private float spinTimer;
    private float spinStartAngle;
    private float spinTotalAngle;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        // Kinematic + MoveRotation so the pegs can push the ticker
        body.isKinematic = true;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        startRotation = transform.rotation;
    }

    public void Spin()
    {
        if (isSpinning) return;
        if (segments == null || segments.Length == 0)
        {
            Debug.LogWarning("SpinWheel: no segments set up");
            return;
        }

        int fullSpins = UnityEngine.Random.Range(minFullSpins, maxFullSpins + 1);
        float randomLandingAngle = UnityEngine.Random.Range(0f, 360f);

        spinStartAngle = currentAngle;
        spinTotalAngle = (fullSpins * 360f + randomLandingAngle) * spinDirection;
        spinTimer = 0f;
        isSpinning = true;
    }

    void FixedUpdate()
    {
        if (!isSpinning) return;

        spinTimer += Time.fixedDeltaTime;
        float windUp = windUpAngle * spinDirection;
        float angleFromStart;

        if (spinTimer < windUpDuration)
        {
            // Ease backwards a little
            float windUpProgress = spinTimer / windUpDuration;
            angleFromStart = -windUp * Mathf.Sin(windUpProgress * Mathf.PI * 0.5f);
        }
        else
        {
            // Release fast, then slow down smoothly (ease out quart)
            float spinProgress = Mathf.Clamp01((spinTimer - windUpDuration) / spinDuration);
            float easedProgress = 1f - Mathf.Pow(1f - spinProgress, 4f);
            angleFromStart = Mathf.Lerp(-windUp, spinTotalAngle, easedProgress);
        }

        currentAngle = spinStartAngle + angleFromStart;
        body.MoveRotation(startRotation * Quaternion.AngleAxis(currentAngle, Vector3.forward));

        if (spinTimer >= windUpDuration + spinDuration)
        {
            isSpinning = false;
            currentAngle = Mathf.Repeat(currentAngle, 360f);

            int segmentIndex = GetSegmentUnderPointer();
            CasinoReward landedReward = segments[segmentIndex];
            Debug.Log("SpinWheel landed on segment " + segmentIndex + " (" + landedReward.label + ") at angle " + currentAngle);

            SpinFinished?.Invoke(landedReward);
        }
    }

    public int GetSegmentUnderPointer()
    {
        float segmentSize = 360f / segments.Length;

        // The pointer stays still, so the part of the wheel under it is the opposite of how far the wheel turned
        float wheelAngleUnderPointer = Mathf.Repeat(-currentAngle + pointerAngleOffset, 360f);
        int segmentIndex = Mathf.FloorToInt(wheelAngleUnderPointer / segmentSize);
        segmentIndex = Mathf.Clamp(segmentIndex, 0, segments.Length - 1);

        if (reverseSegmentOrder)
            segmentIndex = segments.Length - 1 - segmentIndex;

        return segmentIndex;
    }

    // Right-click the component header in Play mode to test without the UI
    [ContextMenu("Test Spin")]
    void TestSpin()
    {
        Spin();
    }
}