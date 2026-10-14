
using UnityEngine;

public class VentureOut : MonoBehaviour
{
    [SerializeField] private Rigidbody playerRigidbody;
    [SerializeField] private Transform exitPoint;

    public void LeaveMenu()
    {
        if (playerRigidbody == null || exitPoint == null)
        {
            Debug.LogWarning(
                "VentureOut: Player/Exit Point is not assigned"
            );
            return;
        }

        UIManager.Instance.CloseAllScreens();

        playerRigidbody.linearVelocity = Vector3.zero;
        playerRigidbody.angularVelocity = Vector3.zero;
        playerRigidbody.position = exitPoint.position;
        playerRigidbody.rotation = exitPoint.rotation;
    }
}
