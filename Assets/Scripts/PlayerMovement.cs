using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(0)]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public InputActionReference move;
    public InputActionReference jump;
    public InputActionReference sprint;
    public InputActionReference crouch;
    public InputActionReference dash;

    public Transform orientation;
    public GravScri gravity;

    private Rigidbody rb;

    // =====================================================
    // MOVEMENT
    // =====================================================

    [Header("Movement")]

    public float walkSpeed = 8f;
    public float sprintSpeed = 14f;
    public float crouchSpeed = 5f;

    public float groundAcceleration = 100f;
    public float groundDeceleration = 80f;

    public float airAcceleration = 60f;
    public float airDeceleration = 3f;

    public float maxSpeed = 25f;

    // =====================================================
    // GROUND
    // =====================================================

    [Header("Ground")]

    public float playerHeight = 2f;
    public float groundCheckExtra = 0.2f;

    public LayerMask whatIsGround;

    private bool grounded;

    public bool Grounded => grounded;

    // =====================================================
    // JUMP
    // =====================================================

    [Header("Jump")]

    public float jumpForce = 9f;

    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;

    private float coyoteTimer;
    private float jumpBufferTimer;

    public float jumpCooldown = 0.1f;

    private bool readyToJump = true;

    // =====================================================
    // CROUCH
    // =====================================================

    [Header("Crouch")]

    public float crouchYScale = 0.5f;

    private float startYScale;

    private bool isCrouching;

    // =====================================================
    // SLIDE
    // =====================================================

    [Header("Slide")]

    public float slideSpeed = 18f;

    public float slideAcceleration = 80f;

    public float slideDeceleration = 20f;

    public float slideDuration = 0.8f;

    private bool sliding;

    private float slideTimer;

    private Vector3 slideDirection;

    // =====================================================
    // WALL RUN
    // =====================================================

    [Header("Wall Run")]

    public float wallCheckDistance = 0.8f;

    public float wallRunSpeed = 16f;

    public float wallRunAcceleration = 80f;

    public float wallStickForce = 8f;

    [Tooltip("Target gravity strength while wall-running.")]
    public float wallRunGravity = 3f;

    public float wallRunDuration = 1.5f;

    [Tooltip("Wall-running requires movement input.")]
    public bool wallRunRequiresInput = true;

    private bool wallRunning;

    private float wallRunTimer;

    private Vector3 wallNormal;

    private Vector3 wallRunDirection;

    // =====================================================
    // WALL JUMP
    // =====================================================

    [Header("Wall Jump")]

    public float wallJumpForce = 10f;

    public float wallJumpAwayForce = 8f;

    // =====================================================
    // DASH
    // =====================================================

    [Header("Dash")]

    public float dashForce = 22f;

    public float dashDuration = 0.15f;

    public float dashCooldown = 0.8f;

    private bool dashing;

    private float dashTimer;

    private float dashCooldownTimer;

    private Vector3 dashDirection;

    // =====================================================
    // INPUT
    // =====================================================

    private float horizontalInput;
    private float verticalInput;

    private Vector3 moveDirection;

    private float currentMoveSpeed;

    // =====================================================
    // STATE
    // =====================================================

    public MovementState state;

    public enum MovementState
    {
        Walking,
        Sprinting,
        Crouching,
        Sliding,
        Air,
        WallRunning,
        Dashing
    }

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError(
                "PlayerMovement requires a Rigidbody.",
                this
            );

            enabled = false;
            return;
        }

        rb.freezeRotation = true;

        startYScale =
            transform.localScale.y;

        if (gravity == null)
            gravity = GetComponent<GravScri>();
    }

    // =====================================================
    // ENABLE
    // =====================================================

    private void OnEnable()
    {
        EnableAction(move);
        EnableAction(jump);
        EnableAction(sprint);
        EnableAction(crouch);
        EnableAction(dash);
    }

    private void OnDisable()
    {
        DisableAction(move);
        DisableAction(jump);
        DisableAction(sprint);
        DisableAction(crouch);
        DisableAction(dash);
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
        ReadInput();

        if (gravity == null)
            return;

        GroundCheck();

        UpdateTimers();

        UpdateState();

        CheckForWall();

        HandleJumpInput();

        HandleCrouchInput();

        HandleDashInput();

        // Proper jump buffering.
        TryConsumeBufferedJump();
    }

    // =====================================================
    // INPUT
    // =====================================================

    private void ReadInput()
    {
        horizontalInput = 0f;
        verticalInput = 0f;

        if (move == null)
            return;

        Vector2 input =
            move.action.ReadValue<Vector2>();

        horizontalInput =
            input.x;

        verticalInput =
            input.y;
    }

    // =====================================================
    // FIXED UPDATE
    // =====================================================

    private void FixedUpdate()
    {
        if (gravity == null)
            return;

        if (dashing)
        {
            DashMovement();
            return;
        }

        if (wallRunning)
        {
            WallRunMovement();
            return;
        }

        if (sliding)
        {
            SlideMovement();
            return;
        }

        NormalMovement();
    }

    // =====================================================
    // NORMAL MOVEMENT
    // =====================================================

    private void NormalMovement()
    {
        Vector3 up =
            gravity.TargetUp;

        Vector3 forward =
            Vector3.ProjectOnPlane(
                orientation != null
                    ? orientation.forward
                    : transform.forward,
                up
            );

        Vector3 right =
            Vector3.ProjectOnPlane(
                orientation != null
                    ? orientation.right
                    : transform.right,
                up
            );

        if (forward.sqrMagnitude > 0.001f)
            forward.Normalize();

        if (right.sqrMagnitude > 0.001f)
            right.Normalize();

        moveDirection =
            forward * verticalInput +
            right * horizontalInput;

        if (moveDirection.sqrMagnitude > 1f)
            moveDirection.Normalize();

        Vector3 desiredVelocity =
            moveDirection *
            currentMoveSpeed;

        Vector3 velocity =
            rb.linearVelocity;

        Vector3 gravityVelocity =
            Vector3.Project(
                velocity,
                -up
            );

        Vector3 horizontalVelocity =
            velocity -
            gravityVelocity;

        float acceleration;

        if (grounded)
        {
            acceleration =
                moveDirection.sqrMagnitude > 0.01f
                ? groundAcceleration
                : groundDeceleration;
        }
        else
        {
            acceleration =
                moveDirection.sqrMagnitude > 0.01f
                ? airAcceleration
                : airDeceleration;
        }

        horizontalVelocity =
            Vector3.MoveTowards(
                horizontalVelocity,
                desiredVelocity,
                acceleration *
                Time.fixedDeltaTime
            );

        if (horizontalVelocity.magnitude >
            maxSpeed)
        {
            horizontalVelocity =
                horizontalVelocity.normalized *
                maxSpeed;
        }

        rb.linearVelocity =
            horizontalVelocity +
            gravityVelocity;
    }

    // =====================================================
    // GROUND
    // =====================================================

    private void GroundCheck()
    {
        Vector3 up =
            gravity.TargetUp;

        float distance =
            playerHeight * 0.5f +
            groundCheckExtra;

        grounded =
            Physics.Raycast(
                transform.position,
                -up,
                distance,
                whatIsGround
            );

        Debug.DrawRay(
            transform.position,
            -up * distance,
            grounded
                ? Color.green
                : Color.red
        );
    }

    // =====================================================
    // STATE
    // =====================================================

    private void UpdateState()
    {
        if (dashing)
        {
            state =
                MovementState.Dashing;

            return;
        }

        if (wallRunning)
        {
            state =
                MovementState.WallRunning;

            currentMoveSpeed =
                wallRunSpeed;

            return;
        }

        if (sliding)
        {
            state =
                MovementState.Sliding;

            currentMoveSpeed =
                slideSpeed;

            return;
        }

        if (isCrouching)
        {
            state =
                MovementState.Crouching;

            currentMoveSpeed =
                crouchSpeed;

            return;
        }

        if (!grounded)
        {
            state =
                MovementState.Air;

            currentMoveSpeed =
                sprintSpeed;

            return;
        }

        if (sprint != null &&
            sprint.action.IsPressed())
        {
            state =
                MovementState.Sprinting;

            currentMoveSpeed =
                sprintSpeed;
        }
        else
        {
            state =
                MovementState.Walking;

            currentMoveSpeed =
                walkSpeed;
        }
    }

    // =====================================================
    // TIMERS
    // =====================================================

    private void UpdateTimers()
    {
        if (grounded)
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;

        if (jumpBufferTimer > 0f)
            jumpBufferTimer -= Time.deltaTime;

        if (dashCooldownTimer > 0f)
            dashCooldownTimer -= Time.deltaTime;

        if (sliding)
        {
            slideTimer -=
                Time.deltaTime;

            // Do not immediately stop the slide.
            // Once the timer reaches zero,
            // SlideMovement switches to braking.
        }

        if (wallRunning)
        {
            wallRunTimer -=
                Time.deltaTime;

            if (wallRunTimer <= 0f)
                StopWallRun();
        }

        if (dashing)
        {
            dashTimer -=
                Time.deltaTime;

            if (dashTimer <= 0f)
                StopDash();
        }
    }

    // =====================================================
    // JUMP
    // =====================================================

    private void HandleJumpInput()
    {
        if (jump == null)
            return;

        if (!jump.action.WasPressedThisFrame())
            return;

        jumpBufferTimer =
            jumpBufferTime;

        if (wallRunning)
        {
            WallJump();

            jumpBufferTimer = 0f;

            return;
        }

        TryConsumeBufferedJump();
    }

    private void TryConsumeBufferedJump()
    {
        if (jumpBufferTimer <= 0f)
            return;

        if (!readyToJump)
            return;

        if (coyoteTimer <= 0f)
            return;

        PerformJump();

        jumpBufferTimer = 0f;
    }

    private void PerformJump()
    {
        readyToJump = false;

        Vector3 up =
            gravity.TargetUp;

        Vector3 velocity =
            rb.linearVelocity;

        Vector3 vertical =
            Vector3.Project(
                velocity,
                up
            );

        if (Vector3.Dot(
            vertical,
            up
        ) < 0f)
        {
            velocity -=
                vertical;
        }

        rb.linearVelocity =
            velocity;

        rb.AddForce(
            up *
            jumpForce,
            ForceMode.Impulse
        );

        coyoteTimer = 0f;

        CancelInvoke(
            nameof(ResetJump)
        );

        Invoke(
            nameof(ResetJump),
            jumpCooldown
        );
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

    // =====================================================
    // CROUCH
    // =====================================================

    private void HandleCrouchInput()
    {
        if (crouch == null)
            return;

        if (!crouch.action.WasPressedThisFrame())
            return;

        if (!isCrouching)
            StartCrouch();
        else
            StopCrouch();
    }

    private void StartCrouch()
    {
        isCrouching = true;

        transform.localScale =
            new Vector3(
                transform.localScale.x,
                crouchYScale,
                transform.localScale.z
            );

        if (grounded &&
            sprint != null &&
            sprint.action.IsPressed())
        {
            StartSlide();
        }
    }

    private void StopCrouch()
    {
        isCrouching = false;

        StopSlide();

        transform.localScale =
            new Vector3(
                transform.localScale.x,
                startYScale,
                transform.localScale.z
            );
    }

    // =====================================================
    // SLIDE
    // =====================================================

    private void StartSlide()
    {
        if (moveDirection.sqrMagnitude <
            0.01f)
            return;

        sliding = true;

        slideTimer =
            slideDuration;

        slideDirection =
            moveDirection.normalized;
    }

    private void SlideMovement()
    {
        Vector3 up =
            gravity.TargetUp;

        Vector3 velocity =
            rb.linearVelocity;

        Vector3 gravityVelocity =
            Vector3.Project(
                velocity,
                -up
            );

        Vector3 horizontal =
            velocity -
            gravityVelocity;

        if (slideTimer > 0f)
        {
            // Accelerate toward slide speed.
            horizontal =
                Vector3.MoveTowards(
                    horizontal,
                    slideDirection *
                    slideSpeed,
                    slideAcceleration *
                    Time.fixedDeltaTime
                );
        }
        else
        {
            // Once the slide duration ends,
            // brake instead of accelerating and
            // decelerating at the same time.
            horizontal =
                Vector3.MoveTowards(
                    horizontal,
                    Vector3.zero,
                    slideDeceleration *
                    Time.fixedDeltaTime
                );

            if (horizontal.sqrMagnitude <
                0.01f)
            {
                StopSlide();
            }
        }

        rb.linearVelocity =
            horizontal +
            gravityVelocity;
    }

    private void StopSlide()
    {
        sliding = false;
        slideTimer = 0f;
    }

    // =====================================================
    // WALL DETECTION
    // =====================================================

    private void CheckForWall()
    {
        if (grounded)
        {
            StopWallRun();
            return;
        }

        // Prevent simply falling beside a wall
        // from automatically starting a wall run.
        if (wallRunRequiresInput &&
            Mathf.Abs(horizontalInput) < 0.01f &&
            Mathf.Abs(verticalInput) < 0.01f)
        {
            StopWallRun();
            return;
        }

        Vector3 up =
            gravity.TargetUp;

        Vector3 baseRight =
            orientation != null
                ? orientation.right
                : transform.right;

        Vector3 right =
            Vector3.ProjectOnPlane(
                baseRight,
                up
            );

        if (right.sqrMagnitude < 0.001f)
        {
            StopWallRun();
            return;
        }

        right.Normalize();

        if (Physics.Raycast(
            transform.position,
            right,
            out RaycastHit rightHit,
            wallCheckDistance,
            whatIsGround
        ))
        {
            StartWallRun(
                rightHit.normal
            );

            return;
        }

        if (Physics.Raycast(
            transform.position,
            -right,
            out RaycastHit leftHit,
            wallCheckDistance,
            whatIsGround
        ))
        {
            StartWallRun(
                leftHit.normal
            );

            return;
        }

        StopWallRun();
    }

    // =====================================================
    // WALL RUN
    // =====================================================

    private void StartWallRun(
        Vector3 normal)
    {
        bool wasAlreadyWallRunning =
            wallRunning;

        wallNormal =
            normal.normalized;

        Vector3 up =
            gravity.TargetUp;

        Vector3 newDirection =
            Vector3.Cross(
                wallNormal,
                up
            );

        if (newDirection.sqrMagnitude <
            0.001f)
        {
            StopWallRun();
            return;
        }

        newDirection.Normalize();

        Transform lookTransform =
            orientation != null
                ? orientation
                : transform;

        if (Vector3.Dot(
            newDirection,
            lookTransform.forward
        ) < 0f)
        {
            newDirection =
                -newDirection;
        }

        // Store the direction when the wall run starts.
        // Don't recalculate its sign every frame.
        if (!wasAlreadyWallRunning)
        {
            wallRunDirection =
                newDirection;

            wallRunTimer =
                wallRunDuration;
        }

        wallRunning = true;
    }

    private void WallRunMovement()
    {
        Vector3 up =
            gravity.TargetUp;

        Vector3 velocity =
            rb.linearVelocity;

        Vector3 gravityVelocity =
            Vector3.Project(
                velocity,
                -up
            );

        Vector3 horizontal =
            velocity -
            gravityVelocity;

        Vector3 targetVelocity =
            wallRunDirection *
            wallRunSpeed;

        horizontal =
            Vector3.MoveTowards(
                horizontal,
                targetVelocity,
                wallRunAcceleration *
                Time.fixedDeltaTime
            );

        rb.linearVelocity =
            horizontal +
            gravityVelocity;

        // Stick to wall.
        rb.AddForce(
            -wallNormal *
            wallStickForce,
            ForceMode.Acceleration
        );

        // GravScri already applies:
        //
        // gravityStrength * gravityMultiplier
        //
        // Counteract enough of it so that the
        // effective wall-run gravity becomes
        // wallRunGravity.
        float normalGravity =
            gravity.GravityStrength *
            gravity.GravityMultiplier;

        float gravityReduction =
            Mathf.Max(
                0f,
                normalGravity -
                wallRunGravity
            );

        rb.AddForce(
            up *
            gravityReduction,
            ForceMode.Acceleration
        );
    }

    private void StopWallRun()
    {
        wallRunning = false;
    }

    // =====================================================
    // WALL JUMP
    // =====================================================

    private void WallJump()
    {
        Vector3 up =
            gravity.TargetUp;

        Vector3 velocity =
            rb.linearVelocity;

        StopWallRun();

        // Remove downward velocity so the wall jump
        // isn't weakened by a fast fall.
        Vector3 vertical =
            Vector3.Project(
                velocity,
                up
            );

        if (Vector3.Dot(
            vertical,
            up
        ) < 0f)
        {
            velocity -=
                vertical;
        }

        rb.linearVelocity =
            velocity;

        rb.AddForce(
            wallNormal *
            wallJumpAwayForce,
            ForceMode.Impulse
        );

        rb.AddForce(
            up *
            wallJumpForce,
            ForceMode.Impulse
        );

        readyToJump = false;

        CancelInvoke(
            nameof(ResetJump)
        );

        Invoke(
            nameof(ResetJump),
            jumpCooldown
        );
    }

    // =====================================================
    // DASH
    // =====================================================

    private void HandleDashInput()
    {
        if (dash == null)
            return;

        if (!dash.action.WasPressedThisFrame())
            return;

        if (dashCooldownTimer > 0f)
            return;

        StartDash();
    }

    private void StartDash()
    {
        Vector3 up =
            gravity.TargetUp;

        Transform lookTransform =
            orientation != null
                ? orientation
                : transform;

        Vector3 forward =
            Vector3.ProjectOnPlane(
                lookTransform.forward,
                up
            );

        Vector3 right =
            Vector3.ProjectOnPlane(
                lookTransform.right,
                up
            );

        if (forward.sqrMagnitude < 0.001f)
            forward = Vector3.Cross(
                right,
                up
            );

        if (forward.sqrMagnitude > 0.001f)
            forward.Normalize();

        if (right.sqrMagnitude > 0.001f)
            right.Normalize();

        dashDirection =
            forward * verticalInput +
            right * horizontalInput;

        if (dashDirection.sqrMagnitude <
            0.01f)
        {
            dashDirection =
                forward;
        }

        dashDirection.Normalize();

        dashing = true;

        dashTimer =
            dashDuration;

        dashCooldownTimer =
            dashCooldown;

        Vector3 gravityVelocity =
            Vector3.Project(
                rb.linearVelocity,
                -up
            );

        rb.linearVelocity =
            gravityVelocity;
    }

    private void DashMovement()
    {
        Vector3 up =
            gravity.TargetUp;

        Vector3 gravityVelocity =
            Vector3.Project(
                rb.linearVelocity,
                -up
            );

        rb.linearVelocity =
            dashDirection *
            dashForce +
            gravityVelocity;
    }

    private void StopDash()
    {
        dashing = false;
    }
}
