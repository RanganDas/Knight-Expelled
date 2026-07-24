using UnityEngine;

public class DoorController : Interactable
{
    [Header("Door")]
    public DoorType doorType;

    [SerializeField] private Transform hinge;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 2f;

    private bool isOpen;
    private bool isOpening;

    private Quaternion closedRotation;
    private Quaternion targetRotation;

    [Header("Locked Door")]
    public ItemData requiredKey;
    public bool consumeKey = true;

    private void Start()
    {
        closedRotation = hinge.localRotation;
        targetRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);

        if (doorType == DoorType.Normal)
            interactionText = "Press E to Open";
        else
            interactionText = "Press E";
    }

    private void Update()
    {
        if (isOpening)
        {
            hinge.localRotation = Quaternion.Slerp(
                hinge.localRotation,
                targetRotation,
                Time.deltaTime * openSpeed);

            if (Quaternion.Angle(hinge.localRotation, targetRotation) < 0.5f)
            {
                hinge.localRotation = targetRotation;
                isOpening = false;
            }
        }
    }

    public override void Interact()
    {
        if (isOpen)
            return;

        if (doorType == DoorType.Normal)
        {
            OpenDoor();
            return;
        }

        if (requiredKey == null)
        {
            Debug.LogError("No key assigned.");
            return;
        }

        if (!InventoryManager.Instance.HasItem(requiredKey))
        {
            UIMessage.Instance.Show("Requires " + requiredKey.itemName);
            return;
        }

        if (consumeKey)
            InventoryManager.Instance.RemoveItem(requiredKey);

        UIMessage.Instance.Show(requiredKey.itemName + " used");

        OpenDoor();
    }

    public override bool CanInteract()
    {
        return !isOpen;
    }

    void OpenDoor()
    {
        isOpen = true;
        isOpening = true;

        UIMessage.Instance.Show("Door Opened");
    }
}