using System.Collections.Generic;
using UnityEngine;

public class Chest : Interactable
{
    [Header("Chest")]
    public Animator animator;

    public List<LootItem> loot = new();

    private bool opened = false;


    [SerializeField] private Transform lootSpawnPoint;
    [SerializeField] private GameObject worldItemPrefab;

    public override bool CanInteract()
    {
        return !opened;
    }

    public override void Interact()
    {
        OpenChest();
    }

    void OpenChest()
    {
        opened = true;

        if (animator != null)
            animator.SetTrigger("Open");

        Invoke(nameof(SpawnLoot), 1f);
    }

    void SpawnLoot()
    {
        foreach (LootItem lootItem in loot)
        {
            GameObject obj = Instantiate(
                worldItemPrefab,
                lootSpawnPoint.position,
                Quaternion.identity);

            WorldItem worldItem = obj.GetComponent<WorldItem>();

            worldItem.Initialize(lootItem.item, lootItem.amount);
        }

        loot.Clear();
    }
}