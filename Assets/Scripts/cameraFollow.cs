using UnityEngine;

/// <summary>
/// Smoothly follows a target with a specified offset and always looks at the target.
/// Attach this script to the camera.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target to Follow")]
    public Transform target;

    [Header("Camera Settings")]
    public Vector3 offset = new(0f, 1f, -2f);
    public float speed = 0.1f;

    /// <summary>
    /// Called after all Update calls. Ensures camera follows the target after it has moved.
    /// </summary>
    void LateUpdate()
    {
        // If no target is assigned, exit
        if (!target) return;

        // Set camera position relative to target
        transform.position = target.position + offset;

        // Make the camera look at the target
        transform.LookAt(target);
    }
}
