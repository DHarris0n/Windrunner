using UnityEngine;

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

    public Vector3 TargetUp => targetUp;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.freezeRotation = true;
    }

    private void FixedUpdate()
    {
        targetUp = Vector3.Slerp(
            targetUp,
            desiredUp,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.AddForce(
            -targetUp * gravityStrength,
            ForceMode.Acceleration
        );

        AlignPlayer();
    }

    // =====================================================
    // SET GRAVITY
    // =====================================================

    public void SetGravity(Vector3 newUp)
    {
        if (newUp.sqrMagnitude < 0.001f)
            return;

        desiredUp = newUp.normalized;
    }

    // =====================================================
    // ALIGN PLAYER
    // =====================================================

    private void AlignPlayer()
    {
        Vector3 forward = Vector3.ProjectOnPlane(
            transform.forward,
            targetUp
        );

        if (forward.sqrMagnitude < 0.001f)
            return;

        forward.Normalize();

        Quaternion targetRotation = Quaternion.LookRotation(
            forward,
            targetUp
        );

        Quaternion newRotation = Quaternion.Slerp(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newRotation);
    }

    // =====================================================
    // DEBUG
    // =====================================================

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;

        Gizmos.DrawRay(
            transform.position,
            -targetUp * 3f
        );
    }
}
