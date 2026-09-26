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

    /*
     * false = looking for enemy
     * true  = enemy selected, looking for surface
     */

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

        hasActiveLash = true;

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
        /*
         * =============================================
         * STAGE 1
         * =============================================
         *
         * No enemy selected yet.
         *
         * Find an enemy under the crosshair.
         */

        if (!selectingEnemySurface)
        {
            SelectEnemy();

            return;
        }

        /*
         * =============================================
         * STAGE 2
         * =============================================
         *
         * Enemy is selected.
         *
         * Now find the surface the player is aiming at.
         */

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

        /*
         * Get the EnemyLashing component from the
         * object OR any parent.
         */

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

        /*
         * Don't select an enemy that's already being
         * controlled by a Lashing.
         */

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

        /*
         * IMPORTANT:
         *
         * This ray now ONLY looks for surfaces.
         *
         * It does NOT look for the enemy.
         */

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
         * Tell the selected enemy to Lash toward
         * THIS surface.
         */

        selectedEnemy.LashToSurface(
            surfaceNormal,
            hit.point
        );

        /*
         * Apply our configurable duration.
         */

        selectedEnemy.SetLashDuration(
            enemyLashDuration
        );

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
