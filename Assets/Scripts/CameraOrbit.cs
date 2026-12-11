
using UnityEngine;

public class CameraOrbit : MonoBehaviour
{
    public Transform target;

    public float distance = 5f;
    public float minDistance = 2f;
    public float maxDistance = 8f;

    public float mouseSensitivity = 3f;
    public float smoothSpeed = 10f;

    public float minVerticalAngle = -20f;
    public float maxVerticalAngle = 65f;

    public float targetHeight = 1.2f;

    private float rotationX;
    private float rotationY = 15f;

    private void LateUpdate()
    {
        if (target == null)
            return;

        rotationX += Input.GetAxis("Mouse X") * mouseSensitivity;
        rotationY -= Input.GetAxis("Mouse Y") * mouseSensitivity;

        rotationY = Mathf.Clamp(
            rotationY,
            minVerticalAngle,
            maxVerticalAngle
        );

        distance -= Input.GetAxis("Mouse ScrollWheel") * 2f;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        Quaternion rotation = Quaternion.Euler(
            rotationY,
            rotationX,
            0f
        );

        Vector3 targetPosition =
            target.position + Vector3.up * targetHeight;

        Vector3 desiredPosition =
            targetPosition - rotation * Vector3.forward * distance;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotation,
            smoothSpeed * Time.deltaTime
        );
    }
}
