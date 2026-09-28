using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BoatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform boatMesh;

    [Header("Speeds")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 90f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float turnAcceleration = 20f;

    private IInputSource inputSource;
    private Rigidbody body;
    private float currentSpeed;
    private float currentTurn;
    private float startingYPosition;
    private void Awake()
    {
        inputSource = GetComponent<IInputSource>();
        body = GetComponent<Rigidbody>();
        startingYPosition = transform.position.y;
    }

    private void Update()
    {
        InputState input = inputSource.ReadInput();

        TurnBoat(input.Move.x);
        MoveBoat(input.Move.y);
    }

    //use move x to rotate the boat mesh which is also the boats forward reference point
    private void TurnBoat(float turnInput)
    {
        if (turnInput != 0)
        {
            // instant, full control while steering
            currentTurn = turnInput * turnSpeed; // deg/sec
        }
        else
        {
            // drift back to 0 when released
            currentTurn = Mathf.MoveTowards(currentTurn, 0f, turnAcceleration * Time.deltaTime);
        }

        boatMesh.Rotate(0f, currentTurn * Time.deltaTime, 0f);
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
}