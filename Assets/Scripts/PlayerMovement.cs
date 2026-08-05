using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]

    public InputActionReference move;

    private float moveSpeed;
    public float walkSpeed;
    public float sprintSpeed;
    public bool Sprint;

    public float groundDrag;

    [Header("Jumping")]

    public float jumpForce;
    public float jumpCooldown;
    public float airMultiplier;
    public bool readyToJump;

    [Header("Crouching")]

    public float crouchSpeed;
    public float crouchYScale;
    private float startYScale;
    public bool Crouch;

    [Header("Ground Check")]

    public float playerHeight;
    public LayerMask whatIsGround;
    bool grounded;

    public Transform orientation;

    float horizontalInput;
    float verticalInput;

    private Vector3 moveDir;

    Rigidbody rb;

    public MovementState state;

    public enum MovementState
    {
        walking, 
        sprinting, 
        crouching,
        air
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        //rb.freezeRotation = true;

        startYScale = transform.localScale.y;
    }

    private void Update()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsGround);

        moveDir = move.action.ReadValue<Vector3>();

        MyInput();
        SpeedControl();
        StateHandler();

        if (grounded)
        {
            rb.linearDamping = groundDrag;
        }
        else 
        { 
            rb.linearDamping = 0;
        }
    }

    private void MyInput()
    {
        horizontalInput = moveDir.x;
        verticalInput = moveDir.z;


    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    

    private void MovePlayer()
    {
        moveDir = orientation.forward * verticalInput + orientation.right * horizontalInput;

        if (grounded)
        {
            rb.AddForce(moveDir.normalized * moveSpeed * 10f, ForceMode.Force);
            Debug.Log("grounded");
        }
        else if(!grounded)
        {
            rb.AddForce(moveDir.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
            Debug.Log("not grounded");
        }
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.angularVelocity.x, 0f, rb.angularVelocity.z);

        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.angularVelocity = new Vector3(limitedVel.x, rb.angularVelocity.y, limitedVel.z);
        }
    }

    private void OnCrouch(InputValue value)
    {
        if (value.isPressed && !Crouch)
        {
            Crouch = !Crouch;

            transform.localScale = new Vector3(transform.localScale.x, crouchYScale, transform.localScale.z);
            rb.AddForce(Vector3.down * 5f, ForceMode.Impulse);
        }
        else if (value.isPressed && Crouch)
        {
            Crouch = !Crouch;
            transform.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);
        }
    }

    private void OnMove(InputValue value)
    {
        moveDir = value.Get<Vector3>();
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed && readyToJump && grounded)
        {
            Debug.Log("jumped");

            readyToJump = false;

            rb.angularVelocity = new Vector3(rb.angularVelocity.x, 0f, rb.angularVelocity.z);

            rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);

            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }
    private void OnSprint(InputValue value)
    {
        if (value.isPressed)
        {
            Sprint = !Sprint;
        }
    }





    private void StateHandler()
    {

        if (Crouch)
        {
            state = MovementState.crouching;
            moveSpeed = crouchSpeed;
        }

        if (grounded && Sprint && !Crouch)
        {
            state = MovementState.sprinting;
            moveSpeed = sprintSpeed;
        }
        else if(grounded && !Sprint && !Crouch)
        {
            state = MovementState.walking;
            moveSpeed = walkSpeed;
        }
        else if (!grounded)
        {
            state = MovementState.air;
            Sprint = false;
        }
    }

    

    private void ResetJump()
    {
        readyToJump = true;
    }
}
