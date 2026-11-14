using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody))]
public class BoatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform boatMesh;
    [SerializeField] private Transform cameraTransform;

    [Header("Speeds")]
    // Speed with 0 engine upgrades. Serialized values are loaded before ANY Awake runs,
    // so other scripts can safely read StartMoveSpeed no matter the script order.
    [FormerlySerializedAs("standardMoveSpeed")]
    [SerializeField] private float baseMoveSpeed = 5f;
    [SerializeField] private float turnSpeed = 90f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float maxSpeed = 40f;
    [SerializeField] private float bossSpeed = 5f;
    [SerializeField] private float bossStopDeceleration = 10f;

    [SerializeField] private float vfxReferenceSpeed = 5f; // "full splash" speed

    [SerializeField] private float bossFightForwardTime = 20f;


    private IInputSource inputSource;
    private Rigidbody body;

    private float currentSpeed;
    private float standardMoveSpeed = -1f; // -1 = not set yet
    private float startingYPosition;

    private float moveSpeedMultiplier;
    private float boostTimer;
    private bool bossFight;
    private bool bossFightForward;
    private float bossFightTimer;

    // Public Properties
    public float CurrentSpeed => currentSpeed;
    // 0 to 1, how fast we are compared to our normal (non-boost) top speed. Used by engine audio.
    public float SpeedPercent => standardMoveSpeed > 0f ? Mathf.Clamp01(Mathf.Abs(currentSpeed) / standardMoveSpeed) : 0f;
    public float MaxSpeed => maxSpeed;
    public float CurrentMoveSpeed => moveSpeedMultiplier;
    public float Acceleration => acceleration;
    public Vector3 ForwardDirection => boatMesh.forward;
    public Vector3 TravelForward => -boatMesh.forward;
    public Vector3 TravelBackward => boatMesh.forward;
    public Vector3 TravelRight => -boatMesh.right;

    public float StandardMoveSpeed => standardMoveSpeed;
    public float StartMoveSpeed => baseMoveSpeed;
    public float VFXReferenceSpeed => vfxReferenceSpeed;

    private void Awake()
    {
        // Only fall back to base if no upgrade/reset has set a speed yet
        // (another script's Awake may have already called SetStandardMoveSpeed).
        if (standardMoveSpeed < 0f) standardMoveSpeed = baseMoveSpeed;
        inputSource = GetComponent<IInputSource>();
        body = GetComponent<Rigidbody>();
        startingYPosition = transform.position.y;
    }

    private void Start()
    {
        moveSpeedMultiplier = standardMoveSpeed;
    }

    public void StartBossFight()
    {
        bossFight = true;
        bossFightForward = true;
        bossFightTimer = bossFightForwardTime;
    }


    public void StopBossFight()
    {
        bossFight = false;
    }
    private void Update()
    {
        if (bossFight)
        {
            Debug.DrawRay(transform.position, -boatMesh.forward * 5f, Color.green);
            Debug.Log("bossSpeed: " + bossSpeed + " | currentSpeed: " + currentSpeed);
            if (bossFightForward)
            {
                // Charge phase: full speed forward
                currentSpeed = bossSpeed;

                bossFightTimer -= Time.deltaTime;
                if (bossFightTimer < 0)
                {
                    bossFightForward = false; // switch to stopping phase
                }
            }
            else
            {
                // Stopping phase: slow down to zero
                currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, bossStopDeceleration * Time.deltaTime);
            }

            body.linearVelocity = -boatMesh.forward * currentSpeed;
            if (Mathf.Abs(body.position.y - startingYPosition) > 0.01f)
            {
                Vector3 correctedPosition = body.position;
                correctedPosition.y = startingYPosition;
                body.position = correctedPosition;
            }
            return;
        }
        InputState input = inputSource.ReadInput();

        float throttle = Mathf.Clamp01(input.Move.magnitude);

        if (!TurnBoat(input.Move))
            throttle = 0f;

        MoveBoat(throttle);

        if (boostTimer > 0f)
        {
            boostTimer -= Time.deltaTime;

            if (boostTimer <= 0f)
            {
                boostTimer = 0f;
                moveSpeedMultiplier = standardMoveSpeed;
            }
        }
    }

    public void TeleportTo(Transform target)
    {
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        currentSpeed = 0f;

        body.position = target.position;
        transform.position = target.position;
        startingYPosition = target.position.y;

        // Mesh faces backwards, so point its forward opposite the travel direction
        boatMesh.rotation = Quaternion.LookRotation(-target.forward);
    }

    public void SetStandardMoveSpeed(float newStandardSpeed)
    {
        standardMoveSpeed = newStandardSpeed;

        // Only apply right away if we're not mid-boost
        bool isBoosting = boostTimer > 0f;
        if (!isBoosting)
        {
            moveSpeedMultiplier = standardMoveSpeed;
        }
    }

    private bool TurnBoat(Vector2 moveInput)
    {
        if (moveInput == Vector2.zero)
            return true;

        Vector3 camForward =
            Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;

        Vector3 camRight =
            Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;

        Vector3 direction =
            camForward * moveInput.y +
            camRight * moveInput.x;

        Quaternion targetRotation = Quaternion.LookRotation(-direction);

        boatMesh.rotation = Quaternion.RotateTowards(
                boatMesh.rotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );

        // Mesh faces backwards, so negative dot = boat is facing the input
        return Vector3.Dot(boatMesh.forward, direction) < 0f;
    }

    private void MoveBoat(float throttleInput)
    {
        float targetSpeed = throttleInput * moveSpeedMultiplier;

        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);

        currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed, maxSpeed);

        body.linearVelocity = -boatMesh.forward * currentSpeed;

        transform.position = new Vector3(transform.position.x, startingYPosition, transform.position.z);
    }

    public void ActivateBoost(
        float speed = 10f,
        float duration = 1f
    )
    {
        moveSpeedMultiplier = speed;
        boostTimer = duration;
    }

    public void TestBoost()
    {
        ActivateBoost(50f, 2f);
    }
}