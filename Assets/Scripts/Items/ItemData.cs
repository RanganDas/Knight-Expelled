using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Game/Item")]
public class ItemData : ScriptableObject
{
    [Header("Basic Info")]
    public string itemName;

    [TextArea]
    public string description;

    public Sprite icon;

    public ItemType itemType;

    [Header("Inventory")]
    public bool stackable;

    public int maxStack = 99;

    [Header("World")]
    public GameObject worldPrefab;

    [Header("Equipment")]
    public bool canEquip = false;

    public EquipmentSlot equipmentSlot;

    [Tooltip("Weapon/Shield prefab held in the hand")]
    public GameObject equippedPrefab;

    [Tooltip("Helmet/Armor/Leggings/Boots skinned mesh prefab")]
    public GameObject armorPrefab;

    [Header("Equipment Stats")]
    public int weight = 0;

    public int attack = 0;
    public int defense = 0;

    [Header("Hand Offset")]
    public Vector3 handPosition;
    public Vector3 handRotation;
    public Vector3 handScale = Vector3.one;

    [Header("Requirements")]

    public int requiredLevel = 1;
    public int requiredStrength = 0;
    public int requiredVigor = 0;
    public int requiredEndurance = 0;

    [Header("Item Settings")]
    public bool canDrop = true;
}