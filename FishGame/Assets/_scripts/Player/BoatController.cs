using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BoatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform boatMesh;
    [SerializeField] private Transform cameraTransform;
    [Header("Speeds")]
    [SerializeField] private float standardMoveSpeed = 5f;
    [SerializeField] private float turnSpeed = 90f;
    [SerializeField] private float acceleration = 20f;

    private IInputSource inputSource;
    private Rigidbody body;
    private float currentSpeed;
    private float startingYPosition;

    private float moveSpeed;
    private float boostTimer;
    private float boostDuration;
    private void Awake()
    {
        inputSource = GetComponent<IInputSource>();
        body = GetComponent<Rigidbody>();
        startingYPosition = transform.position.y;
    }

    private void Start()
    {
        moveSpeed = standardMoveSpeed;
    }
    private void Update()
    {
        InputState input = inputSource.ReadInput();

        TurnBoat(input.Move);
        MoveBoat(Mathf.Clamp01(input.Move.magnitude));

        if (boostTimer > 0)
        {
            boostTimer -= Time.deltaTime;
            if (boostTimer < 0)
            {
                moveSpeed = standardMoveSpeed;
            }
        }
    }

    //rotate the boat mesh toward the held direction relative to the camera
    private void TurnBoat(Vector2 moveInput)
    {
        if (moveInput == Vector2.zero) return;

        // flatten camera axes so up on the stick is away from the camera
        Vector3 camForward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 camRight = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        Vector3 direction = camForward * moveInput.y + camRight * moveInput.x;

        // mesh faces backwards so look opposite the input
        Quaternion targetRotation = Quaternion.LookRotation(-direction);
        boatMesh.rotation = Quaternion.RotateTowards(boatMesh.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    //move player base object based on the y of the move input
    private void MoveBoat(float throttleInput)
    {
        float targetSpeed = throttleInput * moveSpeed;

        // delay speed change for intertia
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
        body.linearVelocity = -boatMesh.forward * currentSpeed;
        transform.position = new Vector3(transform.position.x, startingYPosition, transform.position.z);
    }

    public void ActivateBoost(float speed = 10, float duration = 1)
    {
        moveSpeed = speed;

        boostTimer = duration;
        boostDuration = duration;
    }

    public void TestBoost()
    {
        ActivateBoost(50, 2);
    }
}