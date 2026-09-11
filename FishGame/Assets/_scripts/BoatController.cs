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

    private IInputSource inputSource;
    private Rigidbody body;
    private float currentSpeed;

    private void Awake()
    {
        inputSource = GetComponent<IInputSource>();
        body = GetComponent<Rigidbody>();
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
        float turnAmount = turnInput * turnSpeed * Time.deltaTime;
        boatMesh.Rotate(0f, turnAmount, 0f);
    }

    //move player base object based on the y of the move input
    private void MoveBoat(float throttleInput)
    {
        float targetSpeed = throttleInput * moveSpeed;

        // delay speed change for intertia
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
        body.linearVelocity = boatMesh.forward * currentSpeed;
    }
}