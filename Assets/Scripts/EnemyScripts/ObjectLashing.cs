using UnityEngine;

public class ObjectLashing : MonoBehaviour
{
    public enum LashState
    {
        Normal,
        BeingLashed,
        Hanging,
        Falling
    }

    [Header("Gravity")]
    [Tooltip("Normal downward gravity.")]
    public float gravityStrength = 20f;

    [Header("Lashing")]
    [Tooltip("How strongly the object is pulled toward the designated surface.")]
    public float lashForce = 80f;

    [Tooltip("How long the object remains attached to the surface.")]
    public float lashDuration = 5f;

    [Tooltip("Small gap between the object and the surface.")]
    public float surfaceOffset = 0f;

    private Rigidbody rb;
    private Collider objectCollider;

    private Vector3 targetPosition;
    private Vector3 targetUp = Vector3.up;

    private float lashTimer;

    // =====================================================
    // STATE
    // =====================================================

    public LashState state = LashState.Normal;

    /*
     * IMPORTANT:
     *
     * Falling is NOT considered lashed.
     *
     * This means the object can be selected and lashed
     * again after it has been released.
     */
    public bool IsLashed =>
        state == LashState.BeingLashed ||
        state == LashState.Hanging;

    public bool IsHanging =>
        state == LashState.Hanging;

    public Vector3 TargetUp =>
        targetUp;

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        rb =
            GetComponent<Rigidbody>();

        objectCollider =
            GetComponentInChildren<Collider>();

        if (rb == null)
        {
            Debug.LogError(
                "ObjectLashing requires a Rigidbody.",
                this
            );

            enabled = false;
            return;
        }

        /*
         * We use our own gravity.
         */
        rb.useGravity =
            false;
    }

    // =====================================================
    // FIXED UPDATE
    // =====================================================

    private void FixedUpdate()
    {
        switch (state)
        {
            case LashState.Normal:
                NormalGravity();
                break;

            case LashState.BeingLashed:
                BeingLashed();
                break;

            case LashState.Hanging:
                Hanging();
                break;

            case LashState.Falling:
                Falling();
                break;
        }
    }

    // =====================================================
    // NORMAL GRAVITY
    // =====================================================

    private void NormalGravity()
    {
        rb.AddForce(
            Vector3.down *
            gravityStrength,
            ForceMode.Acceleration
        );
    }

    // =====================================================
    // LASH TO SURFACE
    // =====================================================

    public void LashToSurface(
        Vector3 surfaceNormal,
        Vector3 surfacePoint)
    {
        if (surfaceNormal.sqrMagnitude <
            0.001f)
        {
            return;
        }

        /*
         * Store the surface normal.
         */
        targetUp =
            surfaceNormal.normalized;

        /*
         * Find how far the object's center needs
         * to be from the surface.
         */
        float colliderDistance =
            GetColliderDistanceAlongNormal(
                targetUp
            );

        /*
         * Calculate the final position.
         */
        targetPosition =
            surfacePoint +
            targetUp *
            (
                colliderDistance +
                surfaceOffset
            );

        lashTimer =
            lashDuration;

        state =
            LashState.BeingLashed;

        /*
         * Stop existing movement.
         */
        rb.linearVelocity =
            Vector3.zero;

        rb.angularVelocity =
            Vector3.zero;

        Debug.Log(
            name +
            " LASHED TO SURFACE."
        );
    }

    // =====================================================
    // COLLIDER DISTANCE
    // =====================================================

    private float GetColliderDistanceAlongNormal(
    Vector3 normal)
    {
        if (objectCollider == null)
        {
            return 0f;
        }

        Bounds bounds =
            objectCollider.bounds;

        Vector3 centerToObject =
            bounds.center -
            transform.position;

        /*
         * Project the collider bounds onto the
         * surface normal.
         */
        float radius =
            bounds.extents.x * Mathf.Abs(normal.x) +
            bounds.extents.y * Mathf.Abs(normal.y) +
            bounds.extents.z * Mathf.Abs(normal.z);

        /*
         * Account for the collider's bounds center
         * being offset from the object's transform.
         */
        float centerOffset =
            Vector3.Dot(
                centerToObject,
                normal
            );

        return radius + centerOffset;
    }


    // =====================================================
    // BEING LASHED
    // =====================================================

    private void BeingLashed()
    {
        /*
         * Object lashing does not rotate the object.
         */
        rb.angularVelocity =
            Vector3.zero;

        Vector3 toTarget =
            targetPosition -
            rb.position;

        float distance =
            toTarget.magnitude;

        /*
         * Reached the surface.
         */
        if (distance <= 0.05f)
        {
            ReachSurface();
            return;
        }

        /*
         * Pull directly toward the surface.
         */
        Vector3 direction =
            toTarget.normalized;

        rb.AddForce(
            direction *
            lashForce,
            ForceMode.Acceleration
        );

        /*
         * Count down the duration.
         */
        lashTimer -=
            Time.fixedDeltaTime;

        if (lashTimer <= 0f)
        {
            ReleaseLashing();
        }
    }

    // =====================================================
    // REACH SURFACE
    // =====================================================

    private void ReachSurface()
    {
        /*
         * Put the object exactly against the surface.
         */
        rb.position =
            targetPosition;

        rb.linearVelocity =
            Vector3.zero;

        rb.angularVelocity =
            Vector3.zero;

        /*
         * Now it is actually hanging.
         */
        state =
            LashState.Hanging;
    }

    // =====================================================
    // HANGING
    // =====================================================

    private void Hanging()
    {
        /*
         * Keep the object attached.
         */
        rb.position =
            targetPosition;

        rb.linearVelocity =
            Vector3.zero;

        rb.angularVelocity =
            Vector3.zero;

        /*
         * Count down attachment time.
         */
        lashTimer -=
            Time.fixedDeltaTime;

        if (lashTimer <= 0f)
        {
            ReleaseLashing();
        }
    }

    // =====================================================
    // FALLING
    // =====================================================

    private void Falling()
    {
        /*
         * Do NOT zero linear velocity here.
         *
         * The object needs to actually fall.
         */
        rb.angularVelocity =
            Vector3.zero;

        rb.AddForce(
            Vector3.down *
            gravityStrength,
            ForceMode.Acceleration
        );

        /*
         * Once released, the object is no longer lashed.
         *
         * We don't immediately set Normal here because
         * Falling is useful for keeping the behaviour
         * conceptually separate.
         */
    }

    // =====================================================
    // RELEASE
    // =====================================================

    public void ReleaseLashing()
    {
        if (state ==
            LashState.Normal ||
            state ==
            LashState.Falling)
        {
            return;
        }

        Debug.Log(
            name +
            " LASH RELEASED."
        );

        /*
         * Reset stored surface direction.
         */
        targetUp =
            Vector3.up;

        /*
         * Give the object a small downward push.
         */
        rb.linearVelocity =
            Vector3.down * 2f;

        rb.angularVelocity =
            Vector3.zero;

        /*
         * Object is now falling.
         */
        state =
            LashState.Falling;
    }

    // =====================================================
    // MANUAL RELEASE
    // =====================================================

    public void Release()
    {
        ReleaseLashing();
    }

    // =====================================================
    // DURATION
    // =====================================================

    public void SetLashDuration(
        float duration)
    {
        lashTimer =
            Mathf.Max(
                0f,
                duration
            );
    }

    // =====================================================
    // DEBUG
    // =====================================================

    private void OnDrawGizmosSelected()
    {
        if (state ==
            LashState.Normal)
        {
            return;
        }

        Gizmos.color =
            Color.magenta;

        Gizmos.DrawLine(
            transform.position,
            targetPosition
        );

        Gizmos.DrawSphere(
            targetPosition,
            0.1f
        );
    }
}
