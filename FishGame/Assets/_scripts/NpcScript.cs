using UnityEngine;

public class NpcScript : MonoBehaviour
{
    [SerializeField] private Transform cameraPivot;

    private void Start()
    {
        if (cameraPivot == null)
        {
            cameraPivot = CameraOrbit.instance.cameraPivot;
        }
    }
    private void LateUpdate()
    {
        transform.rotation = Quaternion.Euler(
            0f,
            cameraPivot.eulerAngles.y,
            0f
        );
    }
}