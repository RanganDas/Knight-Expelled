using UnityEngine;

public class WorldItem : Interactable
{
    [Header("Item")]
    [SerializeField] private ItemData item;

    [SerializeField] private int amount = 1;

    public ItemData ItemData => item;

    public int Amount => amount;

    public override void Interact()
    {
        PickupManager.Instance.BeginPickup(this);
    }

    public void Initialize(ItemData newItem, int newAmount)
    {
        item = newItem;
        amount = newAmount;
    }
}