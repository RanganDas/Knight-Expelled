using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerMovementRigidbody : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float rotationSpeed = 10f;

    [Header("Jump")]
    public float jumpHeight = 2f;

    [Header("Grounded Detection")]
    public LayerMask groundLayer;
    public float groundCheckDistance = 0.2f;

    [Header("Falling")]
    public float fallDelay = 0.2f;

    [Header("Landing")]
    public float movementUnlockDelay = 0.2f;

    [Header("References")]
    public Transform cameraTransform;

    private Rigidbody rb;
    private Animator animator;
    private CapsuleCollider capsuleCollider;

    private Vector3 moveInputDirection;
    private bool isRunning;
    private bool jumpRequested;

    private bool isGrounded;
    private bool wasGrounded;

    private bool isJumping;
    private bool movementLocked;

    private Vector3 jumpDirection;
    private float jumpHorizontalSpeed;

    private float airTime;
    private float groundedTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        capsuleCollider = GetComponent<CapsuleCollider>();

        // Freeze rotations so the physics engine doesn't trip the player over edges
        rb.freezeRotation = true;

        // Ensure collision detection is responsive
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        wasGrounded = CheckGrounded();
    }

    void Update()
    {
        // Gather input in Update to prevent missed keystrokes
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        moveInputDirection = new Vector3(horizontal, 0f, vertical).normalized;

        isRunning = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded && !isJumping)
        {
            jumpRequested = true;
        }

        Animate();
    }

    void FixedUpdate()
    {
        isGrounded = CheckGrounded();

        HandleMovement();
        HandleJump();
        HandleFallAndLandDetection();

        wasGrounded = isGrounded;
    }

    void HandleMovement()
    {

        if (movementLocked)
        {
            if (!isGrounded)
            {
                rb.linearVelocity = new Vector3(
                    jumpDirection.x * jumpHorizontalSpeed,
                    rb.linearVelocity.y,
                    jumpDirection.z * jumpHorizontalSpeed);
            }
            else
            {
                // Stop horizontal movement immediately on landing
                rb.linearVelocity = new Vector3(
                    0f,
                    rb.linearVelocity.y,
                    0f);
            }

            return;
        }
        float moveAmount = Mathf.Clamp01(moveInputDirection.magnitude);

        // Allow movement if grounded OR if in mid-air (removes strict ground lock)
        if (!movementLocked && moveAmount > 0.1f)
        {
            float targetAngle = Mathf.Atan2(moveInputDirection.x, moveInputDirection.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            float angle = Mathf.LerpAngle(transform.eulerAngles.y, targetAngle, rotationSpeed * Time.fixedDeltaTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            float currentSpeed = isRunning ? runSpeed : walkSpeed;

            // Apply horizontal velocity, retaining current vertical physics velocity
            Vector3 targetVelocity = moveDir * currentSpeed;
            rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);
        }
        else
        {
            // Stop horizontal movement cleanly when no keys are pressed
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        }
    }

    void HandleJump()
    {
        if (jumpRequested)
        {
            transform.SetParent(null);

            jumpDirection = transform.forward;
            jumpHorizontalSpeed = isRunning ? runSpeed : walkSpeed;

            movementLocked = true;

            float jumpVelocity =
                Mathf.Sqrt(jumpHeight * -2f * Physics.gravity.y);

            rb.linearVelocity = new Vector3(
                jumpDirection.x * jumpHorizontalSpeed,
                jumpVelocity,
                jumpDirection.z * jumpHorizontalSpeed
            );

            animator.ResetTrigger("Jump");
            animator.SetTrigger("Jump");

            isJumping = true;
            jumpRequested = false;
            groundedTimer = 0f;
        }

        // Manage unlocking movement/jump state after landing
        if (isGrounded && !jumpRequested)
        {
            if (rb.linearVelocity.y <= 0.1f)
            {
                groundedTimer += Time.fixedDeltaTime;
                if (groundedTimer >= movementUnlockDelay)
                {
                    isJumping = false;
                    movementLocked = false;

                    jumpDirection = Vector3.zero;
                    jumpHorizontalSpeed = 0f;
                }
            }
        }
        else
        {
            groundedTimer = 0f;
        }
    }

    void HandleFallAndLandDetection()
    {
        if (!isGrounded)
        {
            airTime += Time.fixedDeltaTime;
        }
        else
        {
            airTime = 0f;
        }

        bool isFalling = !isGrounded && !isJumping && airTime > fallDelay && rb.linearVelocity.y < -3f;
        animator.SetBool("IsFalling", isFalling);

        bool justLanded = !wasGrounded && isGrounded;
        if (justLanded)
        {
            animator.SetBool("IsFalling", false);
            animator.SetTrigger("Land");
        }
        else if (!animator.GetCurrentAnimatorStateInfo(0).IsName("Jump_land"))
        {
            animator.SetBool("IsLanded", false);
        }
    }

    void Animate()
    {
        float animationSpeed = 0f;
        if (moveInputDirection.magnitude > 0)
            animationSpeed = isRunning ? 1f : 0.5f;

        animator.SetFloat("Speed", animationSpeed, 0.1f, Time.deltaTime);
        animator.SetBool("IsGrounded", isGrounded);
    }

    bool CheckGrounded()
    {
        // Use a raycast slightly offset from the capsule bottom to find the ground layer
        Vector3 rayStart = transform.position + Vector3.up * 0.1f;
        return Physics.Raycast(rayStart, Vector3.down, groundCheckDistance + 0.1f, groundLayer);
    }

    // ========================================================
    // MOVING PLATFORM SYSTEM (via Physics Parenting)
    // ========================================================
    private void OnCollisionEnter(Collision collision)
    {
        // Make sure the object is tagged as a Platform (or check its layer)
        if (collision.gameObject.CompareTag("Elevator"))
        {
            // Evaluate if we are landing on TOP of the platform
            if (collision.contacts[0].normal.y > 0.5f)
            {
                transform.SetParent(collision.transform);
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Elevator"))
        {
            transform.SetParent(null);
        }
    }
}