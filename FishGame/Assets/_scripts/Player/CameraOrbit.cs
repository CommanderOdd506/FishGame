using UnityEngine;

// Goes on the player root, next to BoatController.
// Rotates the camera pivot using input.Look to orbit the camera around the boat.
public class CameraOrbit : MonoBehaviour
{
    public static CameraOrbit instance;
    [SerializeField] public Transform cameraPivot;
    [SerializeField] private float sensitivity = 1f;

    private IInputSource inputSource;
    private float yaw;
    private float pitch;

    public void SetSensitiviy(float sensitivity)
    {
        this.sensitivity = sensitivity;
    }

    private void Awake()
    {

        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        inputSource = GetComponent<IInputSource>();

        // Start from however the pivot is rotated in the scene so it doesn't snap
        Vector3 startAngles = cameraPivot.localEulerAngles;
        yaw = startAngles.y;
        pitch = startAngles.x;
    }
    public void FaceDirection(Vector3 direction, float newPitch, float yawOffset = 0f)
    {
        yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + yawOffset;
        pitch = newPitch;
        cameraPivot.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }
    private void LateUpdate()
    {
        InputState input = inputSource.ReadInput();

        yaw += input.Look.x * sensitivity;

        cameraPivot.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}