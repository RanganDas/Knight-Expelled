using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class LadderClimb : MonoBehaviour
{
    [Header("Climb Settings")]
    [SerializeField] private float climbSpeed = 5f;
    [SerializeField] private float forwardExitForce = 2f;
    [SerializeField] private PlayerMovementRigidbody mainMovementScript; // Updated reference
    [SerializeField] private Animator animator;
    [SerializeField] private float topAttachOffset = 0.8f;

    private Rigidbody rb;
    private Ladder currentLadder;
    private bool isNearLadder = false;
    private bool isOnLadder = false;


    [SerializeField] private float ladderAttachOffset = 0.4f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Check input in Update
        if (isNearLadder && currentLadder != null && Input.GetKeyDown(KeyCode.E))
        {
            if (!isOnLadder) StartClimbing();
            else StopClimbing();
        }
    }

    void FixedUpdate()
    {
        // Physics logic should happen in FixedUpdate for rigidbodies
        if (isOnLadder && currentLadder != null)
        {
            HandleClimbing();
        }
    }

    private void StartClimbing()
    {
        isOnLadder = true;

        if (mainMovementScript != null)
            mainMovementScript.enabled = false;

        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;

        Vector3 snapPosition = currentLadder.transform.position;
        snapPosition.y = transform.position.y;

        // Offset along the green axis
        snapPosition += currentLadder.transform.up * ladderAttachOffset;

        // If entering from top
        if (transform.position.y > currentLadder.topExitPoint.position.y - 0.3f)
        {
            snapPosition.y = currentLadder.topExitPoint.position.y - topAttachOffset;
        }

        Vector3 lookDir = currentLadder.transform.forward;
        lookDir.y = 0;

        rb.position = snapPosition;
        rb.rotation = Quaternion.LookRotation(lookDir);

        animator.SetBool("IsClimbing", true);
        animator.SetFloat("ClimbSpeed", 0);
    }

    private void HandleClimbing()
    {
        float verticalInput = Input.GetAxisRaw("Vertical");

        animator.SetFloat("ClimbSpeed", verticalInput, 0.1f, Time.fixedDeltaTime);

        // Move the Rigidbody vertically by overriding its velocity
        rb.linearVelocity = new Vector3(0, verticalInput * climbSpeed, 0);

        // Maintain proper rotation while climbing
        Vector3 targetLookDirection = currentLadder.transform.forward;
        targetLookDirection.y = 0;
        rb.rotation = Quaternion.LookRotation(targetLookDirection);

        // --- TOP EXIT LOGIC ---
        if (transform.position.y >= currentLadder.topExitPoint.position.y - 0.2f && verticalInput > 0)
        {
            ClimbToTopLedge();
            return;
        }

        // --- BOTTOM EXIT LOGIC ---
        if (transform.position.y <= currentLadder.bottomExitPoint.position.y && verticalInput < 0)
        {
            StopClimbing();
        }
    }

    private void ClimbToTopLedge()
    {
        // Stop the ladder state before pushing the player
        StopClimbing();

        // Snap to the exact top landing position
        rb.position = currentLadder.topExitPoint.position;

        // Calculate push direction away from the ladder center to step over the lip
        Vector3 ladderToExit = (currentLadder.topExitPoint.position - currentLadder.transform.position);
        ladderToExit.y = 0;
        Vector3 forwardPushDirection = ladderToExit.normalized;

        // Apply a gentle physical forward kick to finish landing
        rb.linearVelocity = forwardPushDirection * forwardExitForce;
    }

    private void StopClimbing()
    {
        isOnLadder = false;

        // Restore standard gravity properties
        rb.useGravity = true;

        if (mainMovementScript != null)
            mainMovementScript.enabled = true;

        animator.SetBool("IsClimbing", false);
        animator.SetFloat("ClimbSpeed", 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ladder") && other.TryGetComponent<Ladder>(out Ladder ladder))
        {
            currentLadder = ladder;
            isNearLadder = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ladder") && other.TryGetComponent<Ladder>(out Ladder ladder))
        {
            if (currentLadder == ladder)
            {
                isNearLadder = false;
                if (!isOnLadder)
                {
                    currentLadder = null;
                }
            }
        }
    }
}