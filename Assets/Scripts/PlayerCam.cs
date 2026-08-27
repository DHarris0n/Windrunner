using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(100)]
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

    [Header("Gravity Camera")]
    [Tooltip("How quickly the camera aligns with a new gravity direction.")]
    public float gravityCameraSmooth = 8f;

    private float xRotation;
    private float zRotation;
    private float yawRotation;

    private Vector2 camDir;
    private Vector2 camRot;

    private Vector3 cameraUp =
        Vector3.up;

    private Quaternion orientationStartLocalRotation =
        Quaternion.identity;

    private void Start()
    {
        Cursor.lockState =
            CursorLockMode.Locked;

        Cursor.visible = false;

        if (gravity != null)
        {
            cameraUp =
                gravity.TargetUp;
        }

        if (orientation != null)
        {
            orientationStartLocalRotation =
                orientation.localRotation;
        }

        if (cameraTransform == null)
            cameraTransform = transform;
    }

    private void Update()
    {
        if (gravity == null)
            return;

        if (orientation == null)
            return;

        camDir = Vector2.zero;
        camRot = Vector2.zero;

        if (look != null)
        {
            camDir =
                look.action.ReadValue<Vector2>();
        }

        if (rotate != null)
        {
            camRot =
                rotate.action.ReadValue<Vector2>();
        }

        float mouseX =
            camDir.x *
            sensX *
            Time.deltaTime;

        float mouseY =
            camDir.y *
            sensY *
            Time.deltaTime;

        float roll =
            camRot.y *
            sensZ *
            Time.deltaTime;

        // Store yaw rather than directly rotating
        // the player Rigidbody.
        yawRotation +=
            mouseX;

        orientation.localRotation =
            Quaternion.AngleAxis(
                yawRotation,
                Vector3.up
            ) *
            orientationStartLocalRotation;

        xRotation -=
            mouseY;

        zRotation +=
            roll;

        xRotation =
            Mathf.Clamp(
                xRotation,
                -90f,
                90f
            );

        UpdateCamera();
    }

    private void UpdateCamera()
    {
        Vector3 targetUp =
            gravity.TargetUp.normalized;

        if (targetUp.sqrMagnitude <
            0.001f)
        {
            targetUp =
                Vector3.up;
        }

        float smoothing =
            Mathf.Clamp01(
                gravityCameraSmooth *
                Time.deltaTime
            );

        cameraUp =
            Vector3.Slerp(
                cameraUp,
                targetUp,
                smoothing
            ).normalized;

        Vector3 forward =
            Vector3.ProjectOnPlane(
                orientation.forward,
                cameraUp
            );

        if (forward.sqrMagnitude <
            0.001f)
        {
            forward =
                Vector3.ProjectOnPlane(
                    transform.forward,
                    cameraUp
                );
        }

        if (forward.sqrMagnitude <
            0.001f)
        {
            forward =
                Vector3.Cross(
                    cameraUp,
                    orientation.right
                );
        }

        if (forward.sqrMagnitude <
            0.001f)
            return;

        forward.Normalize();

        Vector3 right =
            Vector3.Cross(
                cameraUp,
                forward
            );

        if (right.sqrMagnitude <
            0.001f)
            return;

        right.Normalize();

        // Build the gravity-relative camera basis.
        Quaternion baseRotation =
            Quaternion.LookRotation(
                forward,
                cameraUp
            );

        // Pitch around the camera's actual
        // gravity-relative right axis.
        Quaternion pitch =
            Quaternion.AngleAxis(
                xRotation,
                right
            );

        Vector3 pitchedForward =
            pitch *
            forward;

        Vector3 pitchedUp =
            pitch *
            cameraUp;

        // Roll around the camera's current
        // forward axis instead of world Z.
        Quaternion roll =
            Quaternion.AngleAxis(
                zRotation,
                pitchedForward
            );

        Quaternion finalRotation =
            roll *
            pitch *
            baseRotation;

        Transform targetCamera =
            cameraTransform != null
                ? cameraTransform
                : transform;

        targetCamera.rotation =
            finalRotation;
    }
}
