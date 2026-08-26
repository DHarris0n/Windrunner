using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCam : MonoBehaviour
{
    [Header("Input")]
    public InputActionReference look;
    public InputActionReference rotate;

    [Header("Sensitivity")]
    public float sensX = 100f;
    public float sensY = 100f;
    public float sensZ = 100f;

    [Header("References")]
    public Transform orientation;
    public GravScri gravity;

    [Header("Camera")]
    public Transform cameraTransform;

    private float xRotation;
    private float zRotation;

    private Vector2 camDir;
    private Vector2 camRot;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        camDir = look.action.ReadValue<Vector2>();
        camRot = rotate.action.ReadValue<Vector2>();

        float mouseX =
            camDir.x * sensX * Time.deltaTime;

        float mouseY =
            camDir.y * sensY * Time.deltaTime;

        float roll =
            camRot.y * sensZ * Time.deltaTime;

        // Rotate character around current gravity up
        Quaternion yaw = Quaternion.AngleAxis(
            mouseX,
            gravity.TargetUp
        );

        orientation.rotation =
            yaw * orientation.rotation;

        // Camera pitch
        xRotation -= mouseY;

        // Camera roll
        zRotation += roll;

        xRotation = Mathf.Clamp(
            xRotation,
            -90f,
            90f
        );

        UpdateCamera();
    }

    private void UpdateCamera()
    {
        Vector3 up =
            gravity.TargetUp.normalized;

        Vector3 forward =
            Vector3.ProjectOnPlane(
                orientation.forward,
                up
            );

        if (forward.sqrMagnitude < 0.001f)
            return;

        forward.Normalize();

        Quaternion baseRotation =
            Quaternion.LookRotation(
                forward,
                up
            );

        Quaternion pitch =
            Quaternion.AngleAxis(
                xRotation,
                Vector3.right
            );

        Quaternion roll =
            Quaternion.AngleAxis(
                zRotation,
                Vector3.forward
            );

        transform.rotation =
            baseRotation *
            pitch *
            roll;
    }

    private void OnLook(InputValue value)
    {
        camDir = value.Get<Vector2>();
    }

    private void OnRotate(InputValue value)
    {
        camRot = value.Get<Vector2>();
    }
}
