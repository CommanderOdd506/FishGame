using UnityEngine;

public class NpcScript : MonoBehaviour
{
    [SerializeField] private Transform cameraPivot;

    private void LateUpdate()
    {
        transform.rotation = Quaternion.Euler(
            0f,
            cameraPivot.eulerAngles.y,
            0f
        );
    }
}