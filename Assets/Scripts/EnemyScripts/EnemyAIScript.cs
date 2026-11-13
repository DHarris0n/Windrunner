using UnityEngine;
using UnityEngine.AI;

public class EnemyAIScript : MonoBehaviour
{
    [Header("References")]
    public NavMeshAgent agent;
    public Transform player;
    public LayerMask whatIsGround;
    public LayerMask whatIsPlayer;
    public GameObject projectile;

    [Header("Health")]
    public int maxHealth = 5;
    int currentHealth;

    [Header("Patrolling")]
    public Vector3 walkPoint;
    private bool walkPointSet;
    public float walkPointRange = 20f;

    [Header("Attacking")]
    public float timeBetweenAttacks = 3f;
    private bool alreadyAttacked;

    [Header("Rotation")]
    public float rotationSpeed = 10f;

    [Header("States")]
    public float sightRange = 20f;
    public float attackRange = 6f;

    public bool playerInSightRange;
    public bool playerInAttackRange;

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        /*
         * Find player.
         */

        if (player == null)
        {
            GameObject playerObject =
                GameObject.Find("Player");

            if (playerObject != null)
            {
                player =
                    playerObject.transform;
            }
            else
            {
                Debug.LogError(
                    "Enemy cannot find GameObject named 'Player'."
                );
            }
        }

        /*
         * Get NavMeshAgent.
         */

        if (agent == null)
        {
            agent =
                GetComponent<NavMeshAgent>();
        }

        if (agent == null)
        {
            Debug.LogError(
                gameObject.name +
                " does not have a NavMeshAgent!"
            );

            enabled = false;

            return;
        }

        /*
         * We control rotation ourselves.
         */

        agent.updateRotation =
            false;

        agent.updatePosition =
            true;

        agent.isStopped =
            false;

        currentHealth = maxHealth;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    private void Update()
    {
        if (player == null)
            return;

        if (agent == null)
            return;

        if (!agent.enabled)
            return;

        if (!agent.isOnNavMesh)
            return;

        // =================================================
        // PLAYER DETECTION
        // =================================================

        playerInSightRange =
            Physics.CheckSphere(
                transform.position,
                sightRange,
                whatIsPlayer
            );

        playerInAttackRange =
            Physics.CheckSphere(
                transform.position,
                attackRange,
                whatIsPlayer
            );

        // =================================================
        // AI STATES
        // =================================================

        if (!playerInSightRange)
        {
            /*
             * Player is too far away.
             *
             * Patrol.
             */

            Patrolling();
        }
        else if (
            playerInSightRange &&
            !playerInAttackRange
        )
        {
            /*
             * Player is visible but too far away
             * to attack.
             *
             * Chase.
             */

            ChasePlayer();
        }
        else if (
            playerInSightRange &&
            playerInAttackRange
        )
        {
            /*
             * Player is close enough.
             *
             * Attack.
             */

            AttackPlayer();
        }
    }

    // =====================================================
    // PATROLLING
    // =====================================================

    private void Patrolling()
    {
        if (!agent.isOnNavMesh)
            return;

        /*
         * Make sure the agent is moving.
         */

        agent.isStopped =
            false;

        /*
         * Find a new patrol point if necessary.
         */

        if (!walkPointSet)
        {
            SearchWalkPoint();
        }

        if (!walkPointSet)
        {
            return;
        }

        /*
         * Move toward patrol point.
         */

        bool pathFound =
            agent.SetDestination(
                walkPoint
            );

        if (!pathFound)
        {
            walkPointSet =
                false;

            return;
        }

        /*
         * Rotate in movement direction.
         */

        if (agent.hasPath)
        {
            RotateTowards(
                agent.steeringTarget
            );
        }

        /*
         * Check if we reached the patrol point.
         */

        if (!agent.pathPending &&
            agent.remainingDistance <=
            agent.stoppingDistance + 0.5f)
        {
            walkPointSet =
                false;
        }
    }

    // =====================================================
    // SEARCH WALK POINT
    // =====================================================

    private void SearchWalkPoint()
    {
        /*
         * Try several random positions.
         */

        for (int i = 0; i < 10; i++)
        {
            float randomX =
                Random.Range(
                    -walkPointRange,
                    walkPointRange
                );

            float randomZ =
                Random.Range(
                    -walkPointRange,
                    walkPointRange
                );

            Vector3 randomPoint =
                transform.position +
                new Vector3(
                    randomX,
                    0f,
                    randomZ
                );

            /*
             * Find the closest NavMesh position.
             */

            NavMeshHit hit;

            if (NavMesh.SamplePosition(
                randomPoint,
                out hit,
                5f,
                NavMesh.AllAreas
            ))
            {
                walkPoint =
                    hit.position;

                walkPointSet =
                    true;

                return;
            }
        }

        /*
         * No valid point found.
         */

        walkPointSet =
            false;
    }

    // =====================================================
    // CHASE PLAYER
    // =====================================================

    private void ChasePlayer()
    {
        if (!agent.isOnNavMesh)
        {
            return;
        }

        /*
         * Make sure the enemy is moving.
         */

        agent.isStopped =
            false;

        /*
         * Chase the player.
         */

        bool pathFound =
            agent.SetDestination(
                player.position
            );

        if (!pathFound)
        {
            Debug.LogWarning(
                gameObject.name +
                " could not find a path to the player."
            );

            return;
        }

        /*
         * Rotate toward movement direction.
         */

        if (agent.hasPath)
        {
            RotateTowards(
                agent.steeringTarget
            );
        }
    }

    // =====================================================
    // ATTACK PLAYER
    // =====================================================

    private void AttackPlayer()
    {
        if (!agent.isOnNavMesh)
            return;

        /*
         * Stop moving.
         */

        agent.isStopped =
            true;

        /*
         * Face the player.
         */

        RotateTowards(
            player.position
        );

        /*
         * Don't attack every frame.
         */

        if (alreadyAttacked)
        {
            return;
        }

        /*
         * Make sure projectile exists.
         */

        if (projectile == null)
        {
            Debug.LogWarning(
                gameObject.name +
                " has no projectile assigned!"
            );

            return;
        }

        /*
         * Calculate shooting direction.
         */

        Vector3 shootDirection =
            player.position -
            transform.position;

        /*
         * Ignore height difference.
         */

        shootDirection.y =
            0f;

        if (shootDirection.sqrMagnitude <
            0.01f)
        {
            return;
        }

        shootDirection.Normalize();

        /*
         * Spawn projectile in front of enemy.
         */

        Vector3 spawnPosition =
            transform.position +
            shootDirection *
            1.5f;

        /*
         * Spawn projectile.
         */

        GameObject newProjectile =
            Instantiate(
                projectile,
                spawnPosition,
                Quaternion.LookRotation(
                    shootDirection
                )
            );

        /*
         * Give projectile velocity.
         */

        Rigidbody rb =
            newProjectile.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity =
                shootDirection *
                16f;
        }
        else
        {
            Debug.LogWarning(
                "Projectile does not have a Rigidbody!"
            );
        }

        /*
         * Start attack cooldown.
         */

        alreadyAttacked =
            true;

        Invoke(
            nameof(ResetAttack),
            timeBetweenAttacks
        );

        /*
         * Destroy projectile after 2 seconds.
         */

        Destroy(
            newProjectile,
            2f
        );
    }

    // =====================================================
    // ROTATION
    // =====================================================

    private void RotateTowards(
        Vector3 target)
    {
        Vector3 direction =
            target -
            transform.position;

        /*
         * Ignore vertical difference.
         */

        direction.y =
            0f;

        if (direction.sqrMagnitude <
            0.01f)
        {
            return;
        }

        direction.Normalize();

        Quaternion targetRotation =
            Quaternion.LookRotation(
                direction
            );

        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed *
                Time.deltaTime
            );
    }

    // =====================================================
    // ATTACK RESET
    // =====================================================

    private void ResetAttack()
    {
        alreadyAttacked =
            false;
    }

    // =====================================================
    // DAMAGE
    // =====================================================

    public void TakeDamage(
        int damage)
    {
        currentHealth -=
            damage;

        if (currentHealth <= 0)
        {
            /*
             * Stop the NavMeshAgent.
             */

            if (agent != null &&
                agent.enabled)
            {
                agent.isStopped =
                    true;
            }

            /*
             * Cancel any pending attack reset.
             */

            CancelInvoke(
                nameof(ResetAttack)
            );

            /*
             * Destroy enemy.
             */

            Invoke(
                nameof(DestroyEnemy),
                2f
            );
        }
    }

    // =====================================================
    // DESTROY
    // =====================================================

    private void DestroyEnemy()
    {
        Destroy(
            gameObject
        );
    }

    // =====================================================
    // GIZMOS
    // =====================================================

    private void OnDrawGizmosSelected()
    {
        /*
         * Attack range.
         */

        Gizmos.color =
            Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );

        /*
         * Sight range.
         */

        Gizmos.color =
            Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            sightRange
        );

        /*
         * Patrol point.
         */

        if (walkPointSet)
        {
            Gizmos.color =
                Color.blue;

            Gizmos.DrawSphere(
                walkPoint,
                0.25f
            );

            Gizmos.DrawLine(
                transform.position,
                walkPoint
            );
        }
    }
}
