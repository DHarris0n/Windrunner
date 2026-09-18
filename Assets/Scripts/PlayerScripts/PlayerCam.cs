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
    public float gravityCameraSmooth = 8f;

    private float xRotation;
    private float zRotation;

    private Vector3 cameraUp = Vector3.up;

    // Current camera forward direction.
    private Vector3 cameraForward = Vector3.forward;

    private void Start()
    {
        Cursor.lockState =
            CursorLockMode.Locked;

        Cursor.visible = false;

        if (orientation != null)
        {
            cameraUp =
                orientation.up;

            cameraForward =
                orientation.forward;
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

        ReadInput();

        UpdateCamera();
    }

    // =====================================================
    // INPUT
    // =====================================================

    private void ReadInput()
    {
        Vector2 lookInput =
            Vector2.zero;

        Vector2 rotateInput =
            Vector2.zero;

        if (look != null)
        {
            lookInput =
                look.action.ReadValue<Vector2>();
        }

        if (rotate != null)
        {
            rotateInput =
                rotate.action.ReadValue<Vector2>();
        }

        // ---------------------------------------------
        // YAW
        // ---------------------------------------------

        float mouseX =
            lookInput.x *
            sensX *
            Time.deltaTime;

        // Rotate the orientation itself around its
        // CURRENT local up axis.
        //
        // This is important because the player's
        // "up" can now be a wall normal or ceiling normal.
        if (Mathf.Abs(mouseX) > 0.0001f)
        {
            orientation.Rotate(
                Vector3.up,
                mouseX,
                Space.Self
            );
        }

        // ---------------------------------------------
        // PITCH
        // ---------------------------------------------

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

        // ---------------------------------------------
        // ROLL
        // ---------------------------------------------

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
        /*
         * IMPORTANT
         *
         * The camera follows the player's actual
         * orientation, NOT gravity.TargetUp.
         *
         * This prevents the camera from rotating
         * immediately when a Lashing occurs.
         */

        Vector3 targetUp =
            orientation.up.normalized;

        if (targetUp.sqrMagnitude <
            0.001f)
        {
            targetUp =
                Vector3.up;
        }

        // Smooth camera alignment with the player's
        // actual rotation.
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

        // =================================================
        // FORWARD
        // =================================================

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
            return;

        forward.Normalize();

        cameraForward =
            Vector3.Slerp(
                cameraForward,
                forward,
                smoothing
            ).normalized;

        // =================================================
        // RIGHT
        // =================================================

        Vector3 right =
            Vector3.Cross(
                cameraUp,
                cameraForward
            );

        if (right.sqrMagnitude <
            0.001f)
            return;

        right.Normalize();

        // =================================================
        // PITCH
        // =================================================

        Quaternion pitch =
            Quaternion.AngleAxis(
                xRotation,
                right
            );

        Vector3 pitchedForward =
            pitch *
            cameraForward;

        Vector3 pitchedUp =
            pitch *
            cameraUp;

        // =================================================
        // ROLL
        // =================================================

        Quaternion roll =
            Quaternion.AngleAxis(
                zRotation,
                pitchedForward
            );

        // =================================================
        // FINAL CAMERA
        // =================================================

        Quaternion finalRotation =
            roll *
            pitch *
            Quaternion.LookRotation(
                cameraForward,
                cameraUp
            );

        Transform targetCamera =
            cameraTransform != null
                ? cameraTransform
                : transform;

        targetCamera.rotation =
            finalRotation;
    }
}
