using UnityEngine;

public class SurgebindingVFX : MonoBehaviour
{
    [Header("========================================")]
    [Header("NORMAL LASH")]
    [Header("========================================")]

    [Tooltip("Beam/line used for a normal Lashing.")]
    public LineRenderer normalLashBeam;

    [Tooltip("Impact particle effect for normal Lashing.")]
    public ParticleSystem normalLashImpact;

    [Header("========================================")]
    [Header("STRONG LASH")]
    [Header("========================================")]

    [Tooltip("Beam/line used for a Strong Lashing.")]
    public LineRenderer strongLashBeam;

    [Tooltip("Impact particle effect for Strong Lashing.")]
    public ParticleSystem strongLashImpact;

    [Header("========================================")]
    [Header("REVERSE LASH")]
    [Header("========================================")]

    [Tooltip("Particle effect placed around the Reverse-Lashed object.")]
    public ParticleSystem reverseLashEffect;

    [Tooltip("Optional beam pointing toward the Reverse-Lashed object.")]
    public LineRenderer reverseLashBeam;

    [Header("========================================")]
    [Header("ENEMY SELECTION")]
    [Header("========================================")]

    [Tooltip("Effect shown when an enemy has been selected.")]
    public ParticleSystem enemySelectionEffect;

    [Tooltip("Optional line showing the selected enemy.")]
    public LineRenderer enemySelectionBeam;

    [Header("========================================")]
    [Header("ENEMY LASH")]
    [Header("========================================")]

    [Tooltip("Beam connecting the enemy to the selected surface.")]
    public LineRenderer enemyLashBeam;

    [Tooltip("Impact effect on the surface.")]
    public ParticleSystem enemyLashImpact;

    [Tooltip("Optional effect placed on the enemy while being Lashed.")]
    public ParticleSystem enemyLashEffect;

    [Header("========================================")]
    [Header("GENERAL")]
    [Header("========================================")]

    [Tooltip("How quickly beams visually follow moving targets.")]
    public float beamFollowSpeed = 25f;

    private Transform beamStart;
    private Vector3 beamEnd;

    private bool followingEnemy;
    private Transform selectedEnemyTransform;

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        StopAllEffects();
    }

    // =====================================================
    // UPDATE
    // =====================================================

    private void Update()
    {
        /*
         * Keep enemy Lashing beam attached to the enemy
         * while the enemy is moving.
         */

        if (followingEnemy &&
            selectedEnemyTransform != null &&
            enemyLashBeam != null)
        {
            UpdateEnemyLashBeam();
        }
    }

    // =====================================================
    // NORMAL LASH
    // =====================================================

    public void StartNormalLash(
        Vector3 start,
        Vector3 end)
    {
        StopAllEffects();

        SetupBeam(
            normalLashBeam,
            start,
            end
        );

        PlayImpact(
            normalLashImpact,
            end
        );
    }

    // =====================================================
    // STRONG LASH
    // =====================================================

    public void StartStrongLash(
        Vector3 start,
        Vector3 end)
    {
        StopAllEffects();

        SetupBeam(
            strongLashBeam,
            start,
            end
        );

        PlayImpact(
            strongLashImpact,
            end
        );
    }

    // =====================================================
    // REVERSE LASH
    // =====================================================

    public void StartReverseLash(
        Vector3 start,
        Vector3 end)
    {
        StopAllEffects();

        /*
         * Position Reverse Lashing effect on the target.
         */

        if (reverseLashEffect != null)
        {
            reverseLashEffect.transform.position =
                end;

            reverseLashEffect.gameObject.SetActive(
                true
            );

            reverseLashEffect.Play();
        }

        /*
         * Optional beam.
         */

        SetupBeam(
            reverseLashBeam,
            start,
            end
        );
    }

    // =====================================================
    // ENEMY SELECTION
    // =====================================================

    public void StartEnemySelection(
        Transform enemy)
    {
        StopEnemySelection();

        selectedEnemyTransform =
            enemy;

        if (enemySelectionEffect != null)
        {
            enemySelectionEffect.transform.position =
                enemy.position;

            enemySelectionEffect.gameObject.SetActive(
                true
            );

            enemySelectionEffect.Play();
        }

        if (enemySelectionBeam != null)
        {
            enemySelectionBeam.gameObject.SetActive(
                true
            );

            enemySelectionBeam.positionCount =
                2;

            enemySelectionBeam.SetPosition(
                0,
                transform.position
            );

            enemySelectionBeam.SetPosition(
                1,
                enemy.position
            );
        }
    }

    // =====================================================
    // UPDATE ENEMY SELECTION
    // =====================================================

    public void UpdateEnemySelection()
    {
        if (selectedEnemyTransform == null)
            return;

        if (enemySelectionEffect != null)
        {
            enemySelectionEffect.transform.position =
                selectedEnemyTransform.position;
        }

        if (enemySelectionBeam != null)
        {
            enemySelectionBeam.SetPosition(
                0,
                transform.position
            );

            enemySelectionBeam.SetPosition(
                1,
                selectedEnemyTransform.position
            );
        }
    }

    // =====================================================
    // STOP ENEMY SELECTION
    // =====================================================

    public void StopEnemySelection()
    {
        selectedEnemyTransform =
            null;

        if (enemySelectionEffect != null)
        {
            enemySelectionEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            enemySelectionEffect.gameObject.SetActive(
                false
            );
        }

        if (enemySelectionBeam != null)
        {
            enemySelectionBeam.gameObject.SetActive(
                false
            );
        }
    }

    // =====================================================
    // ENEMY LASH
    // =====================================================

    public void StartEnemyLash(
        Transform enemy,
        Vector3 surfacePoint)
    {
        StopEnemySelection();

        selectedEnemyTransform =
            enemy;

        followingEnemy =
            true;

        /*
         * Start beam.
         */

        if (enemyLashBeam != null)
        {
            enemyLashBeam.gameObject.SetActive(
                true
            );

            enemyLashBeam.positionCount =
                2;

            enemyLashBeam.SetPosition(
                0,
                enemy.position
            );

            enemyLashBeam.SetPosition(
                1,
                surfacePoint
            );
        }

        /*
         * Surface impact.
         */

        PlayImpact(
            enemyLashImpact,
            surfacePoint
        );

        /*
         * Effect on enemy.
         */

        if (enemyLashEffect != null)
        {
            enemyLashEffect.transform.position =
                enemy.position;

            enemyLashEffect.gameObject.SetActive(
                true
            );

            enemyLashEffect.Play();
        }
    }

    // =====================================================
    // UPDATE ENEMY LASH
    // =====================================================

    private void UpdateEnemyLashBeam()
    {
        if (enemyLashBeam == null)
            return;

        Vector3 currentStart =
            enemyLashBeam.GetPosition(0);

        Vector3 targetStart =
            selectedEnemyTransform.position;

        Vector3 newStart =
            Vector3.Lerp(
                currentStart,
                targetStart,
                beamFollowSpeed *
                Time.deltaTime
            );

        enemyLashBeam.SetPosition(
            0,
            newStart
        );

        if (enemyLashEffect != null)
        {
            enemyLashEffect.transform.position =
                selectedEnemyTransform.position;
        }
    }

    // =====================================================
    // STOP ENEMY LASH
    // =====================================================

    public void StopEnemyLash()
    {
        followingEnemy =
            false;

        selectedEnemyTransform =
            null;

        if (enemyLashBeam != null)
        {
            enemyLashBeam.gameObject.SetActive(
                false
            );
        }

        if (enemyLashEffect != null)
        {
            enemyLashEffect.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            enemyLashEffect.gameObject.SetActive(
                false
            );
        }

        if (enemyLashImpact != null)
        {
            enemyLashImpact.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );

            enemyLashImpact.gameObject.SetActive(
                false
            );
        }
    }

    // =====================================================
    // BEAM SETUP
    // =====================================================

    private void SetupBeam(
        LineRenderer beam,
        Vector3 start,
        Vector3 end)
    {
        if (beam == null)
            return;

        beam.positionCount =
            2;

        beam.SetPosition(
            0,
            start
        );

        beam.SetPosition(
            1,
            end
        );

        beam.gameObject.SetActive(
            true
        );
    }

    // =====================================================
    // IMPACT
    // =====================================================

    private void PlayImpact(
        ParticleSystem effect,
        Vector3 position)
    {
        if (effect == null)
            return;

        effect.transform.position =
            position;

        effect.gameObject.SetActive(
            true
        );

        effect.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        effect.Play();
    }

    // =====================================================
    // STOP EVERYTHING
    // =====================================================

    public void StopAllEffects()
    {
        StopEnemySelection();

        StopEnemyLash();

        StopParticle(
            normalLashImpact
        );

        StopParticle(
            strongLashImpact
        );

        StopParticle(
            reverseLashEffect
        );

        StopBeam(
            normalLashBeam
        );

        StopBeam(
            strongLashBeam
        );

        StopBeam(
            reverseLashBeam
        );
    }

    // =====================================================
    // STOP PARTICLE
    // =====================================================

    private void StopParticle(
        ParticleSystem effect)
    {
        if (effect == null)
            return;

        effect.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        effect.gameObject.SetActive(
            false
        );
    }

    // =====================================================
    // STOP BEAM
    // =====================================================

    private void StopBeam(
        LineRenderer beam)
    {
        if (beam == null)
            return;

        beam.gameObject.SetActive(
            false
        );
    }
}
