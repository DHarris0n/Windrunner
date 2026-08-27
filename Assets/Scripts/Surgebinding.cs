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

    private void OnEnable()
    {
        EnableAction(lash);
        EnableAction(reverseLash);
        EnableAction(resetLash);
    }

    private void OnDisable()
    {
        DisableAction(lash);
        DisableAction(reverseLash);
        DisableAction(resetLash);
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
    }

    // =====================================================
    // NORMAL LASHING
    // =====================================================

    private void PerformLash()
    {
        if (!TryGetSurface(
            out RaycastHit hit))
        {
            return;
        }

        Vector3 surfaceNormal =
            hit.normal;

        gravity.SetGravity(
            surfaceNormal,
            normalLashMultiplier
        );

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
    // STRONG LASHING
    // =====================================================

    public void StrongLash()
    {
        if (!TryGetSurface(
            out RaycastHit hit))
        {
            return;
        }

        Vector3 surfaceNormal =
            hit.normal;

        // Strong Lashing is now persistent.
        gravity.SetGravity(
            surfaceNormal,
            strongLashMultiplier
        );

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
    // REVERSE LASHING
    // =====================================================

    private void PerformReverseLash()
    {
        if (!TryGetSurface(
            out RaycastHit hit))
        {
            return;
        }

        Vector3 direction =
            hit.normal;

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
    // RESET LASHING
    // =====================================================

    public void ResetLashing()
    {
        if (gravity == null)
            return;

        gravity.ResetGravity();

        Debug.Log(
            "Lashing reset to normal gravity."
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
