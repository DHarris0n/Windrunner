using UnityEngine;
using UnityEngine.InputSystem;

public class Surgebinding : MonoBehaviour
{
    [Header("References")]
    public GravScri gravity;
    public Transform cameraTransform;
    public Rigidbody rb;

    [Header("Input")]
    public InputActionReference lash;
    public InputActionReference reverseLash;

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
    }

    private void OnEnable()
    {
        if (lash != null)
            lash.action.Enable();

        if (reverseLash != null)
            reverseLash.action.Enable();
    }

    private void OnDisable()
    {
        if (lash != null)
            lash.action.Disable();

        if (reverseLash != null)
            reverseLash.action.Disable();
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
    }

    // =====================================================
    // NORMAL LASHING
    // =====================================================

    private void PerformLash()
    {
        if (!TryGetSurface(out RaycastHit hit))
            return;

        // hit.normal points away from the surface.
        // GravScri uses -targetUp as gravity,
        // so this makes gravity pull toward the surface.
        Vector3 lashDirection = hit.normal;

        gravity.SetGravity(
            lashDirection
        );

        Debug.DrawRay(
            hit.point,
            lashDirection * 5f,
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
        if (!TryGetSurface(out RaycastHit hit))
            return;

        Vector3 lashDirection =
            hit.normal;

        gravity.SetGravity(
            lashDirection
        );

        // Additional force for the Strong Lashing.
        rb.AddForce(
            -lashDirection *
            gravity.gravityStrength *
            (strongLashMultiplier - 1f),
            ForceMode.Acceleration
        );

        Debug.DrawRay(
            hit.point,
            lashDirection * 5f,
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
        if (!TryGetSurface(out RaycastHit hit))
            return;

        // hit.normal points away from the surface.
        // This currently launches the player away from it.
        Vector3 direction =
            hit.normal;

        rb.AddForce(
            direction *
            reverseLashForce,
            ForceMode.Impulse
        );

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
    // SURFACE DETECTION
    // =====================================================

    private bool TryGetSurface(
        out RaycastHit hit)
    {
        hit = default;

        if (cameraTransform == null)
            return false;

        Ray ray = new Ray(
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
