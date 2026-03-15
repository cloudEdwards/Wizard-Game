using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player; // Player's transform
    public float smoothSpeed = 0.125f; // Camera smooth follow speed
    public Vector3 offset; // Offset from player to set the camera distance
    public Vector2 minBounds; // Minimum bounds (left-bottom corner of the map)
    public Vector2 maxBounds; // Maximum bounds (top-right corner of the map)

    private Camera cam; // Reference to the camera component

    void Start()
    {
        cam = Camera.main; // Get the main camera
    }

    void LateUpdate()
    {
        // Camera target position with the offset
        Vector3 desiredPosition = player.position + offset;

        // Get the camera's half width and height in world space
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

         // Calculate the minimum and maximum X and Y positions the camera can be in
        float clampedX = Mathf.Clamp(desiredPosition.x, minBounds.x + halfWidth, maxBounds.x - halfWidth);
        float clampedY = Mathf.Clamp(desiredPosition.y, minBounds.y + halfHeight, maxBounds.y - halfHeight);

        // Smoothly transition to the new position
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, new Vector3(clampedX, clampedY, transform.position.z), smoothSpeed);
        
        transform.position = smoothedPosition;
    }

    // Draw Gizmos to see the bounds in the editor
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(new Vector3(minBounds.x, minBounds.y, 0), new Vector3(maxBounds.x, minBounds.y, 0)); // Bottom line
        Gizmos.DrawLine(new Vector3(maxBounds.x, minBounds.y, 0), new Vector3(maxBounds.x, maxBounds.y, 0)); // Right line
        Gizmos.DrawLine(new Vector3(maxBounds.x, maxBounds.y, 0), new Vector3(minBounds.x, maxBounds.y, 0)); // Top line
        Gizmos.DrawLine(new Vector3(minBounds.x, maxBounds.y, 0), new Vector3(minBounds.x, minBounds.y, 0)); // Left line
    }
}
