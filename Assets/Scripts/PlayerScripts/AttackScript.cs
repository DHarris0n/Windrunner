using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.Windows;

public class AttackScript : MonoBehaviour
{
    public InputActionReference attack;

    Animator anim;
    AudioSource audioSource;

    public PlayerMovement Script;
    public Camera cam;

    //Attacking
    public float attackDistance = 3f;
    public float attackDelay = 0.4f;
    public float attackSpeed = 1f;
    public int attackDamage = 5;
    public LayerMask attackLayer;

    public AudioClip swordSwing;
    public AudioClip hitSound;

    bool attacking = false;
    bool readyToAttack = true;
    int attackCount;

    // Animations
    public const string IDLE = "Idle";
    public const string WALK = "Walk";
    public const string ATTACK1 = "Attack 1";
    public const string ATTACK2 = "Attack 2";

    string currentAnimationState;


    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        audioSource = GetComponentInChildren<AudioSource>();
    }

    private void Update()
    {
        if (attack != null && attack.action.WasPressedThisFrame())
        {
            Attack();
        }

        SetAnimations();
    }

    public void Attack()
    {
        if (!readyToAttack || attacking) return;

        readyToAttack = false;
        attacking = true;

        Invoke(nameof(ResetAttack), attackSpeed);
        Invoke(nameof(AttackRaycast), attackDelay);

        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(swordSwing);

        if (attackCount == 0)
        {
            ChangeAnimationState(ATTACK1);
            attackCount++;
        }
        else
        {
            ChangeAnimationState(ATTACK2);
            attackCount = 0;
        }
    }

    void ResetAttack()
    {
        attacking = false;
        readyToAttack = true;
    }

    void AttackRaycast()
    {
        if(Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, attackDistance, attackLayer))
        {
            HitTarget();

            if (hit.transform.TryGetComponent<EnemyAIScript>(out EnemyAIScript enemy))
            {
                enemy.TakeDamage(attackDamage);
            }
        }
    }

    void HitTarget()
    {
        audioSource.pitch = 1;
        audioSource.PlayOneShot(hitSound);
    }

    public void ChangeAnimationState(string newState)
    {
        if (currentAnimationState == newState)
        {
            return;
        }

        currentAnimationState = newState;
        anim.CrossFadeInFixedTime(currentAnimationState, 0.2f);
    }

    void SetAnimations()
    {
        if (!attacking)
        {
            if (Script.state.Equals("Idle"))
            { 
                ChangeAnimationState(IDLE); 
            }
            if (Script.state.Equals("Walking"))
            {
                ChangeAnimationState(WALK);
            }
        }
    }


    private void OnEnable()
    {
        EnableAction(attack);
    }

    private void OnDisable()
    {
        DisableAction(attack);
    }

    private void EnableAction(InputActionReference action)
    {
        if (action != null)
        {
            action.action.Enable();
        }
    }

    private void DisableAction(InputActionReference action)
    {
        if (action != null)
        {
            action.action.Disable();
        }
    }
}
