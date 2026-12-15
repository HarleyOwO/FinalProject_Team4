using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;

    private void LateUpdate()
    {
        if (playerCamera == null)
            return;

        Vector3 facing = transform.position - playerCamera.transform.position;
        facing.y = 0f;

        if (facing.sqrMagnitude < 0.001f)
            return;

        transform.rotation = Quaternion.LookRotation(facing, Vector3.up);
    }
}