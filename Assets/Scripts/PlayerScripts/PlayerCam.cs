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
    [Tooltip("How quickly the camera follows changes in player UP.")]
    public float gravityCameraSmooth = 12f;

    private float xRotation;
    private float zRotation;

    // Smoothed gravity up direction.
    private Vector3 cameraUp = Vector3.up;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (cameraTransform == null)
            cameraTransform = transform;

        if (orientation != null)
        {
            cameraUp = orientation.up;
        }
    }

    private void Update()
    {
        if (gravity == null)
            return;

        if (orientation == null)
            return;

        ReadInput();
        UpdateCamera();
    }

    // =====================================================
    // INPUT
    // =====================================================

    private void ReadInput()
    {
        Vector2 lookInput = Vector2.zero;
        Vector2 rotateInput = Vector2.zero;

        if (look != null)
        {
            lookInput = look.action.ReadValue<Vector2>();
        }

        if (rotate != null)
        {
            rotateInput = rotate.action.ReadValue<Vector2>();
        }

        // =================================================
        // YAW
        // =================================================

        float mouseX =
            lookInput.x *
            sensX *
            Time.deltaTime;

        if (Mathf.Abs(mouseX) > 0.0001f)
        {
            // Immediate yaw.
            // Rotate around the player's CURRENT up axis.
            orientation.Rotate(
                Vector3.up,
                mouseX,
                Space.Self
            );
        }

        // =================================================
        // PITCH
        // =================================================

        float mouseY =
            lookInput.y *
            sensY *
            Time.deltaTime;

        xRotation -= mouseY;

        xRotation =
            Mathf.Clamp(
                xRotation,
                -90f,
                90f
            );

        // =================================================
        // ROLL
        // =================================================

        float roll =
            rotateInput.y *
            sensZ *
            Time.deltaTime;

        zRotation += roll;
    }

    // =====================================================
    // CAMERA
    // =====================================================

    private void UpdateCamera()
    {
        Transform targetCamera =
            cameraTransform != null
                ? cameraTransform
                : transform;

        // =================================================
        // UP
        // =================================================

        Vector3 targetUp =
            orientation.up.normalized;

        if (targetUp.sqrMagnitude < 0.001f)
            targetUp = Vector3.up;

        /*
         * Only gravity alignment is smoothed.
         *
         * Mouse look itself is NOT smoothed.
         * This is what makes the camera feel tight.
         */
        float smoothing =
            1f -
            Mathf.Exp(
                -gravityCameraSmooth *
                Time.deltaTime
            );

        cameraUp =
            Vector3.Slerp(
                cameraUp,
                targetUp,
                smoothing
            ).normalized;

        // =================================================
        // FORWARD
        // =================================================

        /*
         * Get the player's CURRENT forward direction.
         *
         * Do NOT Slerp this.
         *
         * Mouse movement should be reflected immediately.
         */
        Vector3 forward =
            Vector3.ProjectOnPlane(
                orientation.forward,
                cameraUp
            );

        if (forward.sqrMagnitude < 0.001f)
        {
            forward =
                Vector3.ProjectOnPlane(
                    targetCamera.forward,
                    cameraUp
                );
        }

        if (forward.sqrMagnitude < 0.001f)
            return;

        forward.Normalize();

        // =================================================
        // BASE ROTATION
        // =================================================

        Quaternion baseRotation =
            Quaternion.LookRotation(
                forward,
                cameraUp
            );

        // =================================================
        // PITCH
        // =================================================

        Quaternion pitchRotation =
            Quaternion.AngleAxis(
                xRotation,
                baseRotation * Vector3.right
            );

        // =================================================
        // ROLL
        // =================================================

        Quaternion pitchResult =
            pitchRotation *
            baseRotation;

        Vector3 pitchedForward =
            pitchResult * Vector3.forward;

        Quaternion rollRotation =
            Quaternion.AngleAxis(
                zRotation,
                pitchedForward
            );

        // =================================================
        // FINAL
        // =================================================

        targetCamera.rotation =
            rollRotation *
            pitchResult;
    }
}
