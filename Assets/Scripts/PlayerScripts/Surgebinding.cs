using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-50)]
public class Surgebinding : MonoBehaviour
{
    [Header("References")]
    public GravScri gravity;
    public Transform cameraTransform;
    public Rigidbody rb;

    [Header("Input")]
    public InputActionReference lash;
    public InputActionReference reverseLash;
    public InputActionReference resetLash;

    [Tooltip("Press this to rotate toward the active Lashing.")]
    public InputActionReference rotateLash;

    [Header("Lashing")]
    public float lashRange = 100f;

    [Tooltip("Normal Lashing gravity multiplier.")]
    public float normalLashMultiplier = 1f;

    [Tooltip("Strong Lashing gravity multiplier.")]
    public float strongLashMultiplier = 2f;

    [Tooltip("How much Stormlight a Lashing costs.")]
    public float lashCost = 1f;

    [Header("Reverse Lashing")]
    public float reverseLashForce = 20f;

    public float reverseLashCost = 1f;

    private bool hasActiveLash;

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (gravity == null)
            gravity = GetComponent<GravScri>();

        if (gravity == null)
        {
            Debug.LogError(
                "Surgebinding requires a GravScri reference.",
                this
            );

            enabled = false;
        }
    }

    // =====================================================
    // ENABLE
    // =====================================================

    private void OnEnable()
    {
        EnableAction(lash);
        EnableAction(reverseLash);
        EnableAction(resetLash);
        EnableAction(rotateLash);
    }

    private void OnDisable()
    {
        DisableAction(lash);
        DisableAction(reverseLash);
        DisableAction(resetLash);
        DisableAction(rotateLash);
    }

    private void EnableAction(
        InputActionReference action)
    {
        if (action != null)
            action.action.Enable();
    }

    private void DisableAction(
        InputActionReference action)
    {
        if (action != null)
            action.action.Disable();
    }

    // =====================================================
    // UPDATE
    // =====================================================

    private void Update()
    {
        if (lash != null &&
            lash.action.WasPressedThisFrame())
        {
            PerformLash();
        }

        if (reverseLash != null &&
            reverseLash.action.WasPressedThisFrame())
        {
            PerformReverseLash();
        }

        if (resetLash != null &&
            resetLash.action.WasPressedThisFrame())
        {
            ResetLashing();
        }

        if (rotateLash != null &&
            rotateLash.action.WasPressedThisFrame())
        {
            RotateToLash();
        }
    }

    // =====================================================
    // NORMAL LASH
    // =====================================================

    private void PerformLash()
    {
        if (!TryGetSurface(
            out RaycastHit hit))
        {
            return;
        }

        Vector3 surfaceNormal =
            hit.normal.normalized;

        // Gravity points toward the surface.
        gravity.SetGravity(
            surfaceNormal,
            normalLashMultiplier
        );

        // Don't rotate yet.
        gravity.DisableRotation();

        hasActiveLash = true;

        Debug.DrawRay(
            hit.point,
            surfaceNormal * 5f,
            Color.cyan,
            2f
        );

        Debug.Log(
            "Lashing toward: " +
            hit.collider.name
        );
    }

    // =====================================================
    // STRONG LASH
    // =====================================================

    public void StrongLash()
    {
        if (!TryGetSurface(
            out RaycastHit hit))
        {
            return;
        }

        Vector3 surfaceNormal =
            hit.normal.normalized;

        gravity.SetGravity(
            surfaceNormal,
            strongLashMultiplier
        );

        // Don't rotate until requested.
        gravity.DisableRotation();

        hasActiveLash = true;

        Debug.DrawRay(
            hit.point,
            surfaceNormal * 5f,
            Color.blue,
            2f
        );

        Debug.Log(
            "Strong Lashing toward: " +
            hit.collider.name
        );
    }

    // =====================================================
    // ROTATE TO LASH
    // =====================================================

    private void RotateToLash()
    {
        if (!hasActiveLash)
        {
            Debug.Log(
                "No active Lashing."
            );

            return;
        }

        gravity.EnableRotation();

        Debug.Log(
            "Player rotation enabled. " +
            "Rotating feet toward surface."
        );
    }

    // =====================================================
    // REVERSE LASH
    // =====================================================

    private void PerformReverseLash()
    {
        if (!TryGetSurface(
            out RaycastHit hit))
        {
            return;
        }

        Vector3 direction =
            hit.normal.normalized;

        if (rb != null)
        {
            rb.AddForce(
                direction *
                reverseLashForce,
                ForceMode.Impulse
            );
        }

        Debug.DrawRay(
            hit.point,
            direction * 5f,
            Color.magenta,
            2f
        );

        Debug.Log(
            "Reverse Lashing away from: " +
            hit.collider.name
        );
    }

    // =====================================================
    // RESET
    // =====================================================

    public void ResetLashing()
    {
        if (gravity == null)
            return;

        gravity.ResetGravity();

        hasActiveLash = false;

        // Make sure rotation is enabled again.
        gravity.disableRotation = false;

        Debug.Log(
            "Lashing and player rotation reset."
        );
    }


    // =====================================================
    // SURFACE DETECTION
    // =====================================================

    private bool TryGetSurface(
        out RaycastHit hit)
    {
        hit = default;

        if (cameraTransform == null)
            return false;

        if (gravity == null)
            return false;

        Ray ray =
            new Ray(
                cameraTransform.position,
                cameraTransform.forward
            );

        return Physics.Raycast(
            ray,
            out hit,
            lashRange,
            gravity.whatIsGround
        );
    }
}
