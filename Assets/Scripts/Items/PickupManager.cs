using UnityEngine;

public class PickupManager : MonoBehaviour
{
    public static PickupManager Instance;

    private WorldItem currentItem;

    private bool isPickingUp;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void BeginPickup(WorldItem item)
    {
        Debug.Log("BeginPickup: " + item.name);

        if (isPickingUp)
            return;

        currentItem = item;
        isPickingUp = true;

        LootPopupUI.Instance.Show(item.ItemData);
    }

    public void ConfirmPickup()
    {
        if (!isPickingUp)
            return;

        CompletePickup();
    }

    void CompletePickup()
    {
        Debug.Log("CompletePickup called");

        if (currentItem == null)
        {
            Debug.LogError("Current Item is NULL");
            return;
        }

        Debug.Log("Picking up: " + currentItem.name);

        InventoryManager.Instance.AddItem(currentItem.ItemData, currentItem.Amount);

        LootPopupUI.Instance.Hide();

        Destroy(currentItem.gameObject);

        currentItem = null;
        isPickingUp = false;
    }

    public bool IsPickingUp()
    {
        return isPickingUp;
    }
}