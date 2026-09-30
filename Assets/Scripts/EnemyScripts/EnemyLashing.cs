using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Rigidbody))]
public class EnemyLashing : MonoBehaviour
{
    public enum LashState
    {
        Normal,
        BeingLashed,
        Stunned,
        Hanging,
        Falling,
        LandingStunned,
        ReturningRotation
    }

    [Header("Gravity")]
    public float gravityStrength = 20f;

    [Header("Lashing")]
    [Tooltip("How strongly the enemy is pulled toward the surface.")]
    public float lashForce = 80f;

    [Tooltip("Extra distance kept between the enemy and surface.")]
    public float surfaceOffset = 0.05f;

    [Tooltip("How long the enemy remains lashed.")]
    public float lashDuration = 5f;

    [Tooltip("Stun time after hitting the surface.")]
    public float stunDuration = 1f;

    [Header("Rotation")]
    [Tooltip("How quickly the enemy rotates to the Lashing surface after the initial stun.")]
    public float rotationSpeed = 15f;

    [Tooltip("How quickly the enemy rotates back to their original rotation after landing.")]
    public float returnRotationSpeed = 8f;

    [Header("Landing")]
    [Tooltip("Layers considered ground for detecting when the enemy has landed.")]
    public LayerMask groundLayer;

    [Tooltip("How long the enemy remains stunned after landing.")]
    public float landingStunDuration = 0.5f;

    [Tooltip("Maximum distance used when checking for a landing.")]
    public float landingCheckDistance = 0.15f;

    [Header("References")]
    public NavMeshAgent agent;

    private Rigidbody rb;
    private Collider enemyCollider;

    private Vector3 targetUp = Vector3.up;
    private Vector3 targetPosition;

    private float lashTimer;
    private float stunTimer;
    private float landingStunTimer;

    private bool agentWasEnabled;

    // =====================================================
    // ROTATIONS
    // =====================================================

    /*
     * The rotation the enemy had BEFORE the Lashing.
     */
    private Quaternion originalRotation;

    /*
     * The rotation the enemy should have while hanging
     * against the Lashing surface.
     */
    private Quaternion surfaceRotation;

    private bool hasOriginalRotation;

    // =====================================================
    // STATE
    // =====================================================

    public LashState state = LashState.Normal;

    public bool IsLashed =>
        state != LashState.Normal;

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

        enemyCollider =
            GetComponentInChildren<Collider>();

        if (agent == null)
        {
            agent =
                GetComponent<NavMeshAgent>();
        }

        rb.useGravity =
            false;

        rb.freezeRotation =
            true;

        /*
         * The NavMeshAgent must NOT control the enemy's
         * position while physics is controlling it.
         */

        if (agent != null)
        {
            agent.updatePosition =
                true;

            agent.updateRotation =
                false;
        }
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

            case LashState.Stunned:
                Stunned();
                break;

            case LashState.Hanging:
                Hanging();
                break;

            case LashState.Falling:
                Falling();
                break;

            case LashState.LandingStunned:
                LandingStunned();
                break;

            case LashState.ReturningRotation:
                ReturningRotation();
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
    // LASH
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
         * =================================================
         * SAVE ORIGINAL ROTATION
         * =================================================
         *
         * This is the rotation we will return to after
         * the enemy lands again.
         */

        originalRotation =
            rb.rotation;

        hasOriginalRotation =
            true;

        /*
         * Store the surface normal.
         */

        targetUp =
            surfaceNormal.normalized;

        /*
         * Calculate how far the enemy's CENTER needs
         * to be from the surface.
         */

        float colliderDistance =
            GetColliderDistanceAlongNormal(
                targetUp
            );

        targetPosition =
            surfacePoint +
            targetUp *
            (
                colliderDistance +
                surfaceOffset
            );

        /*
         * =================================================
         * CALCULATE SURFACE ROTATION
         * =================================================
         *
         * We calculate this now, but DON'T apply it yet.
         *
         * The enemy will remain in its original rotation
         * while travelling to the wall and during the
         * initial stun.
         */

        surfaceRotation =
            CalculateSurfaceRotation();

        /*
         * Stop all existing movement.
         */

        rb.linearVelocity =
            Vector3.zero;

        rb.angularVelocity =
            Vector3.zero;

        /*
         * Make sure the enemy starts in its original
         * rotation.
         */

        rb.rotation =
            originalRotation;

        /*
         * Disable AI.
         */

        DisableAgent();

        lashTimer =
            lashDuration;

        stunTimer =
            stunDuration;

        landingStunTimer =
            0f;

        state =
            LashState.BeingLashed;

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
        if (enemyCollider == null)
        {
            return 1f;
        }

        Bounds bounds =
            enemyCollider.bounds;

        Vector3 extents =
            bounds.extents;

        Vector3 absNormal =
            new Vector3(
                Mathf.Abs(normal.x),
                Mathf.Abs(normal.y),
                Mathf.Abs(normal.z)
            );

        float distance =
            extents.x * absNormal.x +
            extents.y * absNormal.y +
            extents.z * absNormal.z;

        return distance;
    }

    // =====================================================
    // CALCULATE SURFACE ROTATION
    // =====================================================

    private Quaternion CalculateSurfaceRotation()
    {
        Vector3 up =
            targetUp.normalized;

        /*
         * Start with the enemy's original forward direction.
         */

        Vector3 forward =
            originalRotation *
            Vector3.forward;

        /*
         * Project the original forward direction onto
         * the surface plane.
         */

        forward =
            Vector3.ProjectOnPlane(
                forward,
                up
            );

        /*
         * If the forward direction is invalid, use the
         * original right direction.
         */

        if (forward.sqrMagnitude <
            0.001f)
        {
            forward =
                Vector3.ProjectOnPlane(
                    originalRotation *
                    Vector3.right,
                    up
                );
        }

        /*
         * Final fallback.
         */

        if (forward.sqrMagnitude <
            0.001f)
        {
            forward =
                Vector3.Cross(
                    up,
                    Vector3.right
                );
        }

        if (forward.sqrMagnitude <
            0.001f)
        {
            forward =
                Vector3.Cross(
                    up,
                    Vector3.forward
                );
        }

        forward.Normalize();

        return Quaternion.LookRotation(
            forward,
            up
        );
    }

    // =====================================================
    // BEING LASHED
    // =====================================================

    private void BeingLashed()
    {
        /*
         * IMPORTANT:
         *
         * Do NOT rotate while being pulled.
         *
         * Keep the original rotation.
         */

        /*agent.updatePosition =
                false;*/

        rb.rotation =
            originalRotation;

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

        if (distance <= 0.08f)
        {
            ReachSurface();
            return;
        }

        /*
         * Pull toward the surface.
         */

        Vector3 direction =
            toTarget.normalized;

        rb.AddForce(
            direction *
            lashForce,
            ForceMode.Acceleration
        );

        /*
         * Count down Lashing duration.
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
         * Place the enemy exactly against the surface.
         */

        rb.position =
            targetPosition;

        rb.linearVelocity =
            Vector3.zero;

        rb.angularVelocity =
            Vector3.zero;

        /*
         * IMPORTANT:
         *
         * Still keep the ORIGINAL rotation.
         *
         * The surface rotation will only be applied
         * AFTER the stun timer has finished.
         */

        rb.rotation =
            originalRotation;

        stunTimer =
            stunDuration;

        state =
            LashState.Stunned;

        Debug.Log(
            name +
            " HIT SURFACE."
        );
    }

    // =====================================================
    // STUN
    // =====================================================

    private void Stunned()
    {
        /*
         * Hold the enemy against the surface.
         */

        /*agent.updatePosition =
                true;*/

        rb.position =
            targetPosition;

        rb.linearVelocity =
            Vector3.zero;

        rb.angularVelocity =
            Vector3.zero;

        /*
         * Keep ORIGINAL rotation during stun.
         */

        rb.rotation =
            originalRotation;

        stunTimer -=
            Time.fixedDeltaTime;

        lashTimer -=
            Time.fixedDeltaTime;

        /*
         * Lashing timer expired.
         */

        if (lashTimer <= 0f)
        {
            ReleaseLashing();
            return;
        }

        /*
         * Initial stun finished.
         *
         * NOW rotate toward the Lashing surface.
         */

        if (stunTimer <= 0f)
        {
            state =
                LashState.Hanging;

            Debug.Log(
                name +
                " STUN FINISHED. " +
                "ROTATING TO LASHING SURFACE."
            );
        }
    }

    // =====================================================
    // HANGING
    // =====================================================

    private void Hanging()
    {
        /*
         * Keep the enemy attached to the surface.
         */

        rb.position =
            targetPosition;

        rb.linearVelocity =
            Vector3.zero;

        rb.angularVelocity =
            Vector3.zero;

        /*
         * NOW the enemy is allowed to rotate toward
         * the Lashing surface.
         */

        RotateToSurface();

        lashTimer -=
            Time.fixedDeltaTime;

        if (lashTimer <= 0f)
        {
            ReleaseLashing();
        }
    }

    // =====================================================
    // ROTATE TO SURFACE
    // =====================================================

    private void RotateToSurface()
    {
        float t =
            1f -
            Mathf.Exp(
                -rotationSpeed *
                Time.fixedDeltaTime
            );

        rb.MoveRotation(
            Quaternion.Slerp(
                rb.rotation,
                surfaceRotation,
                t
            )
        );
    }

    // =====================================================
    // FALLING
    // =====================================================

    private void Falling()
    {
        /*
         * The enemy has been released.
         *
         * They keep the Lashing/surface rotation while
         * falling.
         */

        rb.angularVelocity =
            Vector3.zero;

        /*
         * Apply normal gravity.
         */

        rb.AddForce(
            Vector3.down *
            gravityStrength,
            ForceMode.Acceleration
        );

        /*
         * Check if the enemy has landed.
         */

        if (HasLanded())
        {
            rb.linearVelocity =
                Vector3.zero;

            rb.angularVelocity =
                Vector3.zero;

            /*
             * Keep the Lashing rotation during the
             * landing stun.
             */

            landingStunTimer =
                landingStunDuration;

            state =
                LashState.LandingStunned;

            Debug.Log(
                name +
                " LANDED AFTER LASH."
            );
        }
    }

    // =====================================================
    // LANDING CHECK
    // =====================================================

    private bool HasLanded()
    {
        if (enemyCollider == null)
        {
            return Physics.Raycast(
                transform.position,
                Vector3.down,
                landingCheckDistance,
                groundLayer
            );
        }

        Bounds bounds =
            enemyCollider.bounds;

        /*
         * Start near the bottom of the collider.
         */

        Vector3 origin =
            new Vector3(
                bounds.center.x,
                bounds.min.y + 0.02f,
                bounds.center.z
            );

        return Physics.Raycast(
            origin,
            Vector3.down,
            landingCheckDistance,
            groundLayer
        );
    }

    // =====================================================
    // LANDING STUN
    // =====================================================

    private void LandingStunned()
    {
        /*
         * The enemy has landed.
         *
         * DO NOT rotate back yet.
         */

        rb.angularVelocity =
            Vector3.zero;

        rb.linearVelocity =
            Vector3.zero;

        /*
         * Keep the surface/Lashing rotation during the
         * post-landing stun.
         */

        rb.rotation =
            surfaceRotation;

        landingStunTimer -=
            Time.fixedDeltaTime;

        /*
         * Landing stun has finished.
         *
         * NOW start returning to original rotation.
         */

        if (landingStunTimer <= 0f)
        {
            state =
                LashState.ReturningRotation;

            Debug.Log(
                name +
                " LANDING STUN FINISHED. " +
                "RETURNING TO ORIGINAL ROTATION."
            );
        }
    }

    // =====================================================
    // RETURNING ROTATION
    // =====================================================

    private void ReturningRotation()
    {
        /*
         * Normal gravity continues.
         */

        rb.AddForce(
            Vector3.down *
            gravityStrength,
            ForceMode.Acceleration
        );

        rb.angularVelocity =
            Vector3.zero;

        /*
         * Smoothly return to the rotation from before
         * the Lashing.
         */

        float t =
            1f -
            Mathf.Exp(
                -returnRotationSpeed *
                Time.fixedDeltaTime
            );

        rb.MoveRotation(
            Quaternion.Slerp(
                rb.rotation,
                originalRotation,
                t
            )
        );

        /*
         * Once close enough, snap to the exact original
         * rotation.
         */

        if (Quaternion.Angle(
            rb.rotation,
            originalRotation
        ) < 0.5f)
        {
            rb.rotation =
                originalRotation;

            hasOriginalRotation =
                false;

            state =
                LashState.Normal;

            EnableAgent();

            Debug.Log(
                name +
                " RETURNED TO ORIGINAL ROTATION."
            );
        }
    }

    // =====================================================
    // DISABLE AI
    // =====================================================

    private void DisableAgent()
    {
        if (agent == null)
            return;

        agentWasEnabled =
            agent.enabled;

        if (agent.enabled)
        {
            agent.enabled =
                false;
        }
    }

    // =====================================================
    // ENABLE AI
    // =====================================================

    private void EnableAgent()
    {
        if (agent == null)
            return;

        if (!agentWasEnabled)
            return;

        if (agent.enabled)
            return;

        NavMeshHit navHit;

        if (NavMesh.SamplePosition(
            transform.position,
            out navHit,
            2f,
            NavMesh.AllAreas
        ))
        {
            agent.enabled =
                true;

            agent.Warp(
                navHit.position
            );
        }
    }

    // =====================================================
    // RELEASE
    // =====================================================

    public void ReleaseLashing()
    {
        if (state ==
            LashState.Normal)
        {
            return;
        }

        Debug.Log(
            name +
            " LASH RELEASED."
        );

        /*
         * Restore normal gravity direction.
         */

        targetUp =
            Vector3.up;

        /*
         * Give the enemy a little downward velocity.
         */

        rb.linearVelocity =
            Vector3.down * 2f;

        rb.angularVelocity =
            Vector3.zero;

        /*
         * IMPORTANT:
         *
         * At release the enemy keeps the rotation they
         * achieved while hanging on the surface.
         *
         * They will NOT rotate back until:
         *
         * 1. They fall
         * 2. They land
         * 3. Landing stun finishes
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
