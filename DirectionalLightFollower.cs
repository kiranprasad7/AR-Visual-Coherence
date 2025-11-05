using UnityEngine;

public class DirectionalLightFollower : MonoBehaviour
{
    public Transform cameraTransform; // Reference to your camera's transform
    public float distanceFromCamera = 10.0f; // Distance from camera
    public float yOffset = 2.0f; // Vertical offset from camera
    public float rotationSpeed = 5.0f; // Rotation speed

    private void Update()
    {
        if (cameraTransform != null)
        {
            // Calculate the desired position based on camera view
            Vector3 newPosition = cameraTransform.position + cameraTransform.forward * distanceFromCamera;
            newPosition.y = cameraTransform.position.y + yOffset;

            // Move the "DirectionalLightFollower" to the calculated position
            transform.position = Vector3.Lerp(transform.position, newPosition, Time.deltaTime * rotationSpeed);

            // Rotate the "DirectionalLightFollower" to match the camera's forward vector
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(cameraTransform.forward), Time.deltaTime * rotationSpeed);
        }
    }
}
