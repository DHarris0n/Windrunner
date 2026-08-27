using UnityEngine;

[DefaultExecutionOrder(-100)]
public class GravScri : MonoBehaviour
{
    public LayerMask whatIsGround;

    [Header("Gravity")]
    public float gravityStrength = 20f;

    [Header("Rotation")]
    public float rotationSpeed = 3f;

    private Rigidbody rb;

    private Vector3 targetUp = Vector3.up;
    private Vector3 desiredUp = Vector3.up;

    private float gravityMultiplier = 1f;
    private float desiredGravityMultiplier = 1f;

    public Vector3 TargetUp =>
        targetUp;

    public float GravityStrength =>
        gravityStrength;

    public float GravityMultiplier =>
        gravityMultiplier;

    private void Awake()
    {
        rb =
            GetComponent<Rigidbody>();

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

        targetUp =
            Vector3.Slerp(
                targetUp,
                desiredUp,
                rotationT
            ).normalized;

        gravityMultiplier =
            Mathf.Lerp(
                gravityMultiplier,
                desiredGravityMultiplier,
                rotationT
            );

        rb.AddForce(
            -targetUp *
            gravityStrength *
            gravityMultiplier,
            ForceMode.Acceleration
        );

        AlignPlayer();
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
    // RESET GRAVITY
    // =====================================================

    public void ResetGravity()
    {
        desiredUp =
            Vector3.up;

        desiredGravityMultiplier =
            1f;
    }

    // =====================================================
    // ALIGN PLAYER
    // =====================================================

    private void AlignPlayer()
    {
        Vector3 forward =
            Vector3.ProjectOnPlane(
                transform.forward,
                targetUp
            );

        if (forward.sqrMagnitude < 0.001f)
        {
            forward =
                Vector3.ProjectOnPlane(
                    transform.forward,
                    targetUp
                );
        }

        if (forward.sqrMagnitude < 0.001f)
            return;

        forward.Normalize();

        Quaternion targetRotation =
            Quaternion.LookRotation(
                forward,
                targetUp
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
        Gizmos.color =
            Color.blue;

        Gizmos.DrawRay(
            transform.position,
            -targetUp * 3f
        );
    }
}
