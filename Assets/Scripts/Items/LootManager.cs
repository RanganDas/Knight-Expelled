using System.Collections.Generic;
using UnityEngine;

public class LootManager : MonoBehaviour
{
    public static LootManager Instance;

    private Queue<LootItem> lootQueue = new();

    private bool isShowingLoot;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void ShowLoot(List<LootItem> loot)
    {
        if (loot == null || loot.Count == 0)
            return;

        lootQueue.Clear();

        foreach (LootItem item in loot)
            lootQueue.Enqueue(item);

        ShowNextItem();
    }

    private void ShowNextItem()
    {
        if (lootQueue.Count == 0)
        {
            isShowingLoot = false;
            LootPopupUI.Instance.Hide();
            return;
        }

        isShowingLoot = true;

        LootItem loot = lootQueue.Peek();

        LootPopupUI.Instance.Show(loot.item);
    }

    private void Update()
    {
        if (!isShowingLoot)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            LootItem loot = lootQueue.Dequeue();

            InventoryManager.Instance.AddItem(loot.item, loot.amount);

            ShowNextItem();
        }
    }
}