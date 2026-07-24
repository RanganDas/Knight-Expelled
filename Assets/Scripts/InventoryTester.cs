using UnityEngine;

public class InventoryTester : MonoBehaviour
{
    public ItemData testItem;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            InventoryManager.Instance.AddItem(testItem, 1);
            Debug.Log("Added " + testItem.itemName);
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            LootPopupUI.Instance.Show(testItem);
        }
    }
}