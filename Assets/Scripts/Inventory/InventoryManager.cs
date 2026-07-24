using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public List<InventorySlot> inventory = new();

    // UI will subscribe to this later
    public event Action OnInventoryChanged;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public bool AddItem(ItemData item, int amount = 1)
    {
        if (item == null)
            return false;

        // Try stacking first
        if (item.stackable)
        {
            foreach (InventorySlot slot in inventory)
            {
                if (slot.item == item && slot.amount < item.maxStack)
                {
                    int spaceLeft = item.maxStack - slot.amount;
                    int amountToAdd = Mathf.Min(spaceLeft, amount);

                    slot.amount += amountToAdd;
                    amount -= amountToAdd;

                    if (amount <= 0)
                    {
                        OnInventoryChanged?.Invoke();
                        return true;
                    }
                }
            }
        }

        // Create new slots
        while (amount > 0)
        {
            InventorySlot newSlot = new InventorySlot();

            newSlot.item = item;

            if (item.stackable)
            {
                newSlot.amount = Mathf.Min(item.maxStack, amount);
                amount -= newSlot.amount;
            }
            else
            {
                newSlot.amount = 1;
                amount--;
            }

            inventory.Add(newSlot);
        }

        OnInventoryChanged?.Invoke();

        return true;
    }

    public bool RemoveItem(ItemData item, int amount = 1)
    {
        if (item == null)
            return false;

        for (int i = inventory.Count - 1; i >= 0; i--)
        {
            InventorySlot slot = inventory[i];

            if (slot.item == item)
            {
                if (slot.amount > amount)
                {
                    slot.amount -= amount;
                    OnInventoryChanged?.Invoke();
                    return true;
                }
                else
                {
                    amount -= slot.amount;
                    inventory.RemoveAt(i);

                    if (amount <= 0)
                    {
                        OnInventoryChanged?.Invoke();
                        return true;
                    }
                }
            }
        }

        return false;
    }

    public bool HasItem(ItemData item)
    {
        foreach (InventorySlot slot in inventory)
        {
            if (slot.item == item)
                return true;
        }

        return false;
    }

    public int GetItemCount(ItemData item)
    {
        int total = 0;

        foreach (InventorySlot slot in inventory)
        {
            if (slot.item == item)
                total += slot.amount;
        }

        return total;
    }
}