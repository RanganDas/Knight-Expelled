using UnityEngine;

public class ItemDropper : MonoBehaviour
{
    public static ItemDropper Instance;

    [SerializeField] private Transform dropPoint;

    private void Awake()
    {
        Instance = this;
    }

    public void Drop(ItemData item, int amount)
    {
        if (item == null)
        {
            Debug.LogError("Trying to drop a null item.");
            return;
        }

        if (item.worldPrefab == null)
        {
            Debug.LogError(item.itemName + " has no World Prefab assigned!");
            return;
        }

        GameObject obj = Instantiate(
            item.worldPrefab,
            dropPoint.position,
            Quaternion.identity);

        WorldItem worldItem = obj.GetComponent<WorldItem>();

        if (worldItem == null)
        {
            Debug.LogError("World Prefab is missing the WorldItem component!");
            return;
        }

        worldItem.Initialize(item, amount);
    }
}