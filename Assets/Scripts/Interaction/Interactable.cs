using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [Header("Interaction")]
    public string interactionText = "Press E";

    public virtual bool CanInteract()
    {
        return true;
    }

    public abstract void Interact();
}