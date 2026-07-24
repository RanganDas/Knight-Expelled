using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private float interactDistance = 2f;
    [SerializeField] private LayerMask interactLayer;
    [SerializeField] private Transform cameraTransform;

    private Interactable currentInteractable;

    void Update()
    {
        // If pickup popup is open, E confirms pickup
        if (PickupManager.Instance != null && PickupManager.Instance.IsPickingUp())
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                PickupManager.Instance.ConfirmPickup();
            }

            return;
        }

        CheckInteraction();

        if (currentInteractable != null &&
            currentInteractable.CanInteract() &&
            Input.GetKeyDown(KeyCode.E))
        {
            currentInteractable.Interact();
        }
    }

    void CheckInteraction()
    {
        currentInteractable = null;

        InteractionUI.Instance.Hide();

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayer))
        {
            currentInteractable = hit.collider.GetComponentInParent<Interactable>();

            if (currentInteractable != null &&
                currentInteractable.CanInteract())
            {
                InteractionUI.Instance.Show(currentInteractable.interactionText);
            }
        }
    }
}