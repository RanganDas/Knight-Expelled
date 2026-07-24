using UnityEngine;
using System.Collections;

public class ElevatorController : MonoBehaviour
{
    [Header("References")]
    public Transform platform; // Ensure this object has a Rigidbody component set to 'Is Kinematic' = true!
    public Transform topPoint;
    public Transform bottomPoint;
    public ElevatorSwitch button;

    [Header("Settings")]
    public float speed = 2f;
    public float resetDelay = 1f;

    private bool moving;
    private bool atTop;

    public bool CanUse => !moving;

    private Rigidbody platformRb;

    void Start()
    {
        // Try to grab the Rigidbody on the platform. 
        // If it's missing, we grab it or remind you to add it.
        platformRb = platform.GetComponent<Rigidbody>();
        if (platformRb == null)
        {
            platformRb = platform.gameObject.AddComponent<Rigidbody>();
        }

        // Essential physics settings for moving platforms
        platformRb.isKinematic = true;
        platformRb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    public void Activate()
    {
        if (moving)
            return;

        StartCoroutine(MoveElevator());
    }

    IEnumerator MoveElevator()
    {
        moving = true;

        Vector3 target = atTop ? bottomPoint.position : topPoint.position;

        // Keep moving until we are close to the target
        while (Vector3.Distance(platform.position, target) > 0.01f)
        {
            // Calculate the next step position
            Vector3 nextPosition = Vector3.MoveTowards(
                platform.position,
                target,
                speed * Time.deltaTime);

            // CRITICAL: Move using the Rigidbody instead of the Transform.
            // This ensures the physics engine pulls the player smoothly along with it.
            platformRb.MovePosition(nextPosition);

            yield return null;
        }

        // Snap precisely to target at the end
        platformRb.MovePosition(target);
        platform.position = target;

        atTop = !atTop;

        yield return new WaitForSeconds(resetDelay);

        if (button != null)
        {
            button.ResetButton();
        }

        moving = false;
    }

    // ====================================================================
    // PASSENGER METHODS REMOVED: 
    // The PlayerMovementRigidbody handles parenting via collisions now!
    // ====================================================================
}