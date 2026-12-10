using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    [Header("Target & Positioning")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Damping Settings")]
    [SerializeField] private float smoothTime = 0.25f;

    // Internal velocity reference used by SmoothDamp
    private Vector3 currentVelocity = Vector3.zero;

    private void LateUpdate()
    {
        if (target == null) return;

        // Calculate the desired world position without inheriting target rotation
        Vector3 targetPosition = target.position + offset;

        // Smoothly interpolate from current position to target position
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);
    }
}
