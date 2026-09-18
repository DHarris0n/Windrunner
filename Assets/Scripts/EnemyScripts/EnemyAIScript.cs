using UnityEngine;
using UnityEngine.AI;

public class EnemyAIScript : MonoBehaviour
{
    public NavMeshAgent agent;

    public Transform player;

    public LayerMask whatIsGround, whatIsPlayer;

    public GameObject projectile;

    public float health;

    // Patrolling
    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;

    // Attacking
    public float timeBetweenAttacks;
    bool alreadyAttacked;

    // Rotation
    public float rotationSpeed = 10f;

    // States
    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;

    private void Awake()
    {
        player = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();

        // Stop NavMeshAgent from controlling rotation
        agent.updateRotation = false;
    }

    private void Update()
    {
        // Check for sight and attack range
        playerInSightRange = Physics.CheckSphere(
            transform.position,
            sightRange,
            whatIsPlayer
        );

        playerInAttackRange = Physics.CheckSphere(
            transform.position,
            attackRange,
            whatIsPlayer
        );

        if (!playerInSightRange && !playerInAttackRange)
        {
            Patrolling();
        }
        else if (playerInSightRange && !playerInAttackRange)
        {
            ChasePlayer();
        }
        else if (playerInSightRange && playerInAttackRange)
        {
            AttackPlayer();
        }
    }

    private void Patrolling()
    {
        if (!walkPointSet)
        {
            SearchWalkPoint();
        }

        if (walkPointSet)
        {
            agent.SetDestination(walkPoint);

            // Face the direction we're walking
            RotateTowards(agent.steeringTarget);
        }

        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        // Walkpoint reached
        if (distanceToWalkPoint.magnitude < 1f)
        {
            walkPointSet = false;
        }
    }

    private void SearchWalkPoint()
    {
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(
            transform.position.x + randomX,
            transform.position.y,
            transform.position.z + randomZ
        );

        if (Physics.Raycast(
            walkPoint,
            -transform.up,
            2f,
            whatIsGround
        ))
        {
            walkPointSet = true;
        }
    }

    private void ChasePlayer()
    {
        agent.SetDestination(player.position);

        // Face the direction we're moving
        RotateTowards(agent.steeringTarget);
    }

    private void AttackPlayer()
    {
        // Stop moving
        agent.SetDestination(transform.position);

        // Face the player
        RotateTowards(player.position);

        if (!alreadyAttacked)
        {
            // Direction the enemy is facing
            Vector3 shootDirection = transform.forward;

            // Spawn the projectile slightly in front of the enemy
            Vector3 spawnPosition = transform.position + shootDirection * 1.5f;

            // Create projectile
            GameObject newProjectile = Instantiate(
                projectile,
                spawnPosition,
                Quaternion.LookRotation(shootDirection)
            );

            // Get projectile Rigidbody
            Rigidbody rb = newProjectile.GetComponent<Rigidbody>();

            // Shoot in the enemy's forward direction
            rb.linearVelocity = shootDirection * 32f;

            alreadyAttacked = true;

            Invoke(nameof(ResetAttack), timeBetweenAttacks);

            Destroy(newProjectile, 2f);
        }
    }


    private void RotateTowards(Vector3 target)
    {
        // Get direction to target
        Vector3 direction = target - transform.position;

        // Ignore vertical difference
        direction.y = 0f;

        // Don't rotate if we're already at the target
        if (direction.sqrMagnitude < 0.01f)
        {
            return;
        }

        // Calculate the rotation we want
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        // Smoothly rotate
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Invoke(nameof(DestroyEnemy), 2f);
        }
    }

    private void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            sightRange
        );
    }
}
