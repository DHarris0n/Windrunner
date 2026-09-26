using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-50)]
public class Surgebinding : MonoBehaviour
{
    [Header("References")]
    public GravScri gravity;
    public Transform cameraTransform;
    public Rigidbody rb;

    [Header("Visual Effects")]
    public SurgebindingVFX vfx;

    [Header("Input")]
    public InputActionReference lash;
    public InputActionReference reverseLash;
    public InputActionReference resetLash;
    public InputActionReference enemyLash;

    [Tooltip("Press this to rotate toward the active Lashing.")]
    public InputActionReference rotateLash;

    [Header("Lashing")]
    public float basicLashRange = 100f;
    public float reverseLashRange = 20f;

    [Header("Enemy Lashing")]
    [Tooltip("Layers that can be selected as enemy targets.")]
    public LayerMask enemyLayer;

    [Tooltip("Layers that can be selected as Lashing surfaces.")]
    public LayerMask enemyLashSurfaceLayer;

    [Tooltip("How long the enemy remains Lashed.")]
    public float enemyLashDuration = 5f;

    [Header("Reverse Lashing")]
    public float reverseLashRadius = 20f;
    public float reverseLashForce = 50f;
    public float reverseLashDuration = 5f;

    [Header("Normal Lashing")]
    public float normalLashMultiplier = 1f;
    public float strongLashMultiplier = 2f;

    // =====================================================
    // NORMAL LASH
    // =====================================================

    private bool hasActiveLash;

    // =====================================================
    // ENEMY LASH
    // =====================================================

    private EnemyLashing selectedEnemy;

    private bool selectingEnemySurface;

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (gravity == null)
            gravity = GetComponent<GravScri>();

        if (vfx == null)
            vfx = GetComponent<SurgebindingVFX>();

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
        EnableAction(enemyLash);
        EnableAction(rotateLash);
    }

    private void OnDisable()
    {
        DisableAction(lash);
        DisableAction(reverseLash);
        DisableAction(resetLash);
        DisableAction(enemyLash);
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

        if (enemyLash != null &&
            enemyLash.action.WasPressedThisFrame())
        {
            EnemyLashingInput();
        }

        if (rotateLash != null &&
            rotateLash.action.WasPressedThisFrame())
        {
            RotateToLash();
        }

        /*
         * Keep the enemy selection VFX updated.
         */

        if (selectingEnemySurface &&
            vfx != null)
        {
            vfx.UpdateEnemySelection();
        }
    }

    // =====================================================
    // NORMAL LASH
    // =====================================================

    private void PerformLash()
    {
        if (!TryGetBasicSurface(
            out RaycastHit hit))
        {
            return;
        }

        Vector3 surfaceNormal =
            hit.normal.normalized;

        gravity.SetGravity(
            surfaceNormal,
            normalLashMultiplier
        );

        gravity.DisableRotation();

        hasActiveLash =
            true;

        /*
         * NORMAL LASH VFX
         */

        if (vfx != null)
        {
            vfx.StartNormalLash(
                transform.position,
                hit.point
            );
        }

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
        if (!TryGetBasicSurface(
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

        gravity.DisableRotation();

        hasActiveLash =
            true;

        /*
         * STRONG LASH VFX
         */

        if (vfx != null)
        {
            vfx.StartStrongLash(
                transform.position,
                hit.point
            );
        }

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
            "Player rotation enabled."
        );
    }

    // =====================================================
    // ENEMY LASH INPUT
    // =====================================================

    private void EnemyLashingInput()
    {
        if (!selectingEnemySurface)
        {
            SelectEnemy();

            return;
        }

        SelectEnemySurface();
    }

    // =====================================================
    // SELECT ENEMY
    // =====================================================

    private void SelectEnemy()
    {
        if (cameraTransform == null)
            return;

        Ray ray =
            new Ray(
                cameraTransform.position,
                cameraTransform.forward
            );

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            reverseLashRange,
            enemyLayer
        ))
        {
            Debug.Log(
                "No enemy found."
            );

            return;
        }

        EnemyLashing enemy =
            hit.collider.GetComponentInParent<
                EnemyLashing
            >();

        if (enemy == null)
        {
            Debug.Log(
                "Hit an object on the enemy layer, " +
                "but it has no EnemyLashing component."
            );

            return;
        }

        if (enemy.IsLashed)
        {
            Debug.Log(
                "That enemy is already Lashed."
            );

            return;
        }

        selectedEnemy =
            enemy;

        selectingEnemySurface =
            true;

        /*
         * ENEMY SELECTION VFX
         */

        if (vfx != null)
        {
            vfx.StartEnemySelection(
                enemy.transform
            );
        }

        Debug.DrawRay(
            hit.point,
            hit.normal * 3f,
            Color.yellow,
            2f
        );

        Debug.Log(
            "ENEMY SELECTED: " +
            enemy.name +
            ". Now select a surface."
        );
    }

    // =====================================================
    // SELECT SURFACE
    // =====================================================

    private void SelectEnemySurface()
    {
        if (selectedEnemy == null)
        {
            ResetEnemySelection();
            return;
        }

        if (cameraTransform == null)
            return;

        Ray ray =
            new Ray(
                cameraTransform.position,
                cameraTransform.forward
            );

        if (!Physics.Raycast(
            ray,
            out RaycastHit hit,
            basicLashRange,
            enemyLashSurfaceLayer
        ))
        {
            Debug.Log(
                "No valid Lashing surface found."
            );

            return;
        }

        Vector3 surfaceNormal =
            hit.normal.normalized;

        /*
         * Tell enemy to Lash.
         */

        selectedEnemy.LashToSurface(
            surfaceNormal,
            hit.point
        );

        selectedEnemy.SetLashDuration(
            enemyLashDuration
        );

        /*
         * ENEMY LASH VFX
         */

        if (vfx != null)
        {
            vfx.StartEnemyLash(
                selectedEnemy.transform,
                hit.point
            );
        }

        Debug.DrawRay(
            hit.point,
            surfaceNormal * 5f,
            Color.magenta,
            3f
        );

        Debug.Log(
            "Enemy " +
            selectedEnemy.name +
            " Lashed to " +
            hit.collider.name
        );

        ResetEnemySelection();
    }

    // =====================================================
    // RESET ENEMY TARGET
    // =====================================================

    private void ResetEnemySelection()
    {
        selectedEnemy =
            null;

        selectingEnemySurface =
            false;

        if (vfx != null)
        {
            vfx.StopEnemySelection();
        }
    }

    // =====================================================
    // REVERSE LASH
    // =====================================================

    private void PerformReverseLash()
    {
        if (!TryGetReverseSurface(
            out RaycastHit hit))
        {
            return;
        }

        GameObject target =
            hit.collider.gameObject;

        GravitySource source =
            target.GetComponent<GravitySource>();

        if (source == null)
        {
            source =
                target.AddComponent<GravitySource>();
        }

        source.Initialize(
            reverseLashRadius,
            reverseLashForce,
            reverseLashDuration,
            rb
        );

        /*
         * REVERSE LASH VFX
         */

        if (vfx != null)
        {
            vfx.StartReverseLash(
                transform.position,
                hit.point
            );
        }

        Debug.DrawRay(
            hit.point,
            hit.normal * 5f,
            Color.magenta,
            2f
        );
    }

    // =====================================================
    // RESET EVERYTHING
    // =====================================================

    public void ResetLashing()
    {
        if (gravity != null)
        {
            gravity.ResetGravity();

            gravity.disableRotation =
                false;
        }

        hasActiveLash =
            false;

        /*
         * Stop ability VFX.
         */

        if (vfx != null)
        {
            vfx.StopAllEffects();
        }

        /*
         * Cancel enemy selection.
         */

        ResetEnemySelection();
    }

    // =====================================================
    // NORMAL SURFACE
    // =====================================================

    private bool TryGetBasicSurface(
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
            basicLashRange,
            gravity.whatIsGround
        );
    }

    // =====================================================
    // REVERSE SURFACE
    // =====================================================

    private bool TryGetReverseSurface(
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
            reverseLashRange,
            gravity.whatIsGround
        );
    }
}
