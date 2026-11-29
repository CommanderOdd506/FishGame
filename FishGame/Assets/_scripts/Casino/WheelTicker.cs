using UnityEngine;

// Put this on the ticker (the object with the HingeJoint).
// Makes the ticker's physics more stable at high wheel speeds,
// and optionally plays a tick sound whenever a peg hits it.
[RequireComponent(typeof(Rigidbody))]
public class WheelTicker : MonoBehaviour
{
    [Header("Sound")]
    // AudioManager one-shot index. Leave at -1 for no sound.
    public int tickSoundIndex = -1;

    // Stops a burst of ticks from one peg scraping past
    public float minTimeBetweenTicks = 0.04f;

    [Header("Physics Stability")]
    // How fast physics may push the ticker out of a peg. The default is basically
    // infinite, which causes the violent pops at high speed. Lower = calmer.
    public float maxDepenetrationVelocity = 3f;

    // More iterations = the hinge holds its shape better when hit hard
    public int solverIterations = 20;
    public int solverVelocityIterations = 10;
    public SpinWheel wheel;          // drag the wheel in
    public float minHitSpeed = 0.3f;
    private float lastTickTime;

    void Awake()
    {
        Rigidbody tickerBody = GetComponent<Rigidbody>();
        tickerBody.maxDepenetrationVelocity = maxDepenetrationVelocity;
        tickerBody.solverIterations = solverIterations;
        tickerBody.solverVelocityIterations = solverVelocityIterations;
        tickerBody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        tickerBody.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (tickSoundIndex < 0 || AudioManager.instance == null) return;
        if (wheel != null && !wheel.IsSpinning) return;
        if (collision.relativeVelocity.magnitude < minHitSpeed) return;
        if (Time.time - lastTickTime < minTimeBetweenTicks) return;

        lastTickTime = Time.time;
        AudioManager.instance.PlayOneShot(tickSoundIndex);
    }
}