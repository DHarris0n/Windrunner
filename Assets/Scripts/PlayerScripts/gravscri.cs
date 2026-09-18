using UnityEngine;

[DefaultExecutionOrder(-100)]
public class GravScri : MonoBehaviour
{
    public LayerMask whatIsGround;

    [Header("Gravity")]
    public float gravityStrength = 20f;

    [Header("Rotation")]
    [Tooltip("How quickly the player rotates toward the new gravity direction.")]
    public float rotationSpeed = 3f;

    private Rigidbody rb;

    private Vector3 targetUp = Vector3.up;
    private Vector3 desiredUp = Vector3.up;

    private float gravityMultiplier = 1f;
    private float desiredGravityMultiplier = 1f;

    [Header("Rotation Control")]
    [Tooltip("When true, gravity changes but the player does not rotate.")]
    public bool disableRotation = true;

    public Vector3 TargetUp => targetUp;

    public float GravityStrength =>
        gravityStrength;

    public float GravityMultiplier =>
        gravityMultiplier;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError(
                "GravScri requires a Rigidbody.",
                this
            );

            enabled = false;
            return;
        }

        rb.freezeRotation = true;
    }

    private void FixedUpdate()
    {
        float rotationT =
            Mathf.Clamp01(
                rotationSpeed *
                Time.fixedDeltaTime
            );

        // Smooth gravity direction.
        targetUp =
            Vector3.Slerp(
                targetUp,
                desiredUp,
                rotationT
            ).normalized;

        // Smooth gravity strength.
        gravityMultiplier =
            Mathf.Lerp(
                gravityMultiplier,
                desiredGravityMultiplier,
                rotationT
            );

        // Apply gravity.
        rb.AddForce(
            -targetUp *
            gravityStrength *
            gravityMultiplier,
            ForceMode.Acceleration
        );

        // Only rotate the player when rotation is enabled.
        if (!disableRotation)
        {
            AlignPlayer();
        }
    }

    // =====================================================
    // SET GRAVITY
    // =====================================================

    public void SetGravity(
        Vector3 newUp)
    {
        SetGravity(
            newUp,
            1f
        );
    }

    public void SetGravity(
        Vector3 newUp,
        float multiplier)
    {
        if (newUp.sqrMagnitude < 0.001f)
            return;

        desiredUp =
            newUp.normalized;

        desiredGravityMultiplier =
            Mathf.Max(
                0f,
                multiplier
            );
    }

    // =====================================================
    // GRAVITY MULTIPLIER
    // =====================================================

    public void SetGravityMultiplier(
        float multiplier)
    {
        desiredGravityMultiplier =
            Mathf.Max(
                0f,
                multiplier
            );
    }

    // =====================================================
    // ROTATION
    // =====================================================

    public void EnableRotation()
    {
        disableRotation = false;
    }

    public void DisableRotation()
    {
        disableRotation = true;
    }

    // =====================================================
    // RESET
    // =====================================================

    public void ResetGravity()
    {
        desiredUp =
            Vector3.up;

        desiredGravityMultiplier =
            1f;

        targetUp =
            Vector3.up;

        gravityMultiplier =
            1f;

        // Reset the player's physical rotation.
        Vector3 currentForward =
            transform.forward;

        Vector3 flatForward =
            Vector3.ProjectOnPlane(
                currentForward,
                Vector3.up
            );

        if (flatForward.sqrMagnitude <
            0.001f)
        {
            flatForward =
                Vector3.forward;
        }

        flatForward.Normalize();

        Quaternion uprightRotation =
            Quaternion.LookRotation(
                flatForward,
                Vector3.up
            );

        rb.rotation =
            uprightRotation;
    }


    // =====================================================
    // ALIGN PLAYER
    // =====================================================

    private void AlignPlayer()
    {
        Vector3 up =
            targetUp.normalized;

        // Preserve the player's current facing direction
        // as much as possible while changing UP.
        Vector3 forward =
            rb.rotation *
            Vector3.forward;

        forward =
            Vector3.ProjectOnPlane(
                forward,
                up
            );

        if (forward.sqrMagnitude <
            0.001f)
        {
            forward =
                Vector3.ProjectOnPlane(
                    rb.rotation *
                    Vector3.right,
                    up
                );
        }

        if (forward.sqrMagnitude <
            0.001f)
            return;

        forward.Normalize();

        Quaternion targetRotation =
            Quaternion.LookRotation(
                forward,
                up
            );

        Quaternion newRotation =
            Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                Mathf.Clamp01(
                    rotationSpeed *
                    Time.fixedDeltaTime
                )
            );

        rb.MoveRotation(
            newRotation
        );
    }


    // =====================================================
    // DEBUG
    // =====================================================

    private void OnDrawGizmos()
    {
        // Gravity direction.
        Gizmos.color =
            Color.blue;

        Gizmos.DrawRay(
            transform.position,
            -targetUp * 3f
        );

        // Player UP / surface normal.
        Gizmos.color =
            Color.green;

        Gizmos.DrawRay(
            transform.position,
            targetUp * 2f
        );
    }
}
