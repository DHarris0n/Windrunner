
using UnityEngine;

public class ArmsFollowCamera : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;

    [Header("Local Offset")]
    public Vector3 localPosition =
        new Vector3(0.25f, -0.3f, 0.5f);

    public Vector3 localRotation =
        Vector3.zero;

    private void LateUpdate()
    {
        if (cameraTransform == null)
            return;

        // Keep the arms at a fixed offset
        // relative to the camera.
        transform.SetPositionAndRotation(
            cameraTransform.TransformPoint(localPosition),
            cameraTransform.rotation *
            Quaternion.Euler(localRotation)
        );
    }
}
