using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance;

    [Header("References")]
    public Transform itemList;
    public InventorySlotUI slotPrefab;

    private ItemType currentCategory = ItemType.Weapon;

    private InventorySlotUI selectedSlot;


    [Header("Details")]

    [SerializeField] private Image selectedIcon;

    [SerializeField] private TMP_Text selectedName;

    [SerializeField] private TMP_Text selectedDescription;

    [SerializeField] private Button equipButton;

    [SerializeField] private Button useButton;

    [SerializeField] private Button dropButton;


    [Header("Equipped Items")]
    [SerializeField] private Image rightHandIcon;
    [SerializeField] private Image leftHandIcon;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged += RefreshInventory;
            RefreshInventory();
        }

        if (EquipmentManager.Instance != null)
        {
            EquipmentManager.Instance.OnEquipmentChanged += RefreshEquipmentUI;
            RefreshEquipmentUI();
        }
    }

    private void OnDisable()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged -= RefreshInventory;

        if (EquipmentManager.Instance != null)
            EquipmentManager.Instance.OnEquipmentChanged -= RefreshEquipmentUI;
    }

    private void Start()
    {
        equipButton.interactable = false;
        useButton.interactable = false;
        dropButton.interactable = false;

        selectedIcon.sprite = null;
        selectedName.text = "";
        selectedDescription.text = "";

        RefreshInventory();
        RefreshEquipmentUI();
        ClearSelection();

    }

    public void SelectSlot(InventorySlotUI slotUI)
    {
        selectedSlot = slotUI;

        InventorySlot slot = slotUI.GetSlot();


        selectedIcon.enabled = true;
        //selectedIcon.sprite = slot.item.icon;

        selectedIcon.sprite = slot.item.icon;

        selectedName.text = slot.item.itemName;

        selectedDescription.text = slot.item.description;

        equipButton.interactable = false;
        useButton.interactable = false;
        dropButton.interactable = slot.item.canDrop;

        switch (slot.item.itemType)
        {
            case ItemType.Weapon:
            case ItemType.Shield:
            case ItemType.Armor:

                equipButton.interactable = true;
                break;

            case ItemType.Consumable:

                useButton.interactable = true;
                break;
        }
    }

    public void RefreshInventory()
    {
        Debug.Log("Inventory Count: " + InventoryManager.Instance.inventory.Count);

        foreach (Transform child in itemList)
            Destroy(child.gameObject);

        foreach (InventorySlot slot in InventoryManager.Instance.inventory)
        {
            if (slot.item.itemType != currentCategory)
                continue;

            InventorySlotUI uiSlot = Instantiate(slotPrefab, itemList);

            uiSlot.Setup(slot);
        }
    }

    

    public void ShowWeapons()
    {
        ShowCategory(ItemType.Weapon);
    }

    public void ShowShields()
    {
        ShowCategory(ItemType.Shield);
    }

    public void ShowArmor()
    {
        ShowCategory(ItemType.Armor);
    }

    public void ShowConsumables()
    {
        ShowCategory(ItemType.Consumable);
    }

    public void ShowMaterials()
    {
        ShowCategory(ItemType.Material);
    }

    public void ShowKeyItems()
    {
        ShowCategory(ItemType.KeyItem);
    }

    private void ShowCategory(ItemType category)
    {
        currentCategory = category;
        RefreshInventory();
    }

    public void DropSelectedItem()
    {
        if (selectedSlot == null)
            return;

        InventorySlot slot = selectedSlot.GetSlot();

        if (!slot.item.canDrop)
        {
            UIMessage.Instance.Show("Cannot drop this item.");
            return;
        }

        // Don't allow dropping equipped items
        if (EquipmentManager.Instance.IsEquipped(slot.item))
        {
            Debug.Log("Unequip the item before dropping.");
            return;
        }

        if (slot.item.stackable)
        {
            DropQuantityUI.Instance.Open(slot);
            return;
        }

        ItemDropper.Instance.Drop(slot.item, 1);

        InventoryManager.Instance.RemoveItem(slot.item, 1);

        ClearSelection();
    }

    public void ClearSelection()
    {
        selectedSlot = null;

        selectedIcon.sprite = null;
        selectedIcon.enabled = false;

        selectedName.text = "";
        selectedDescription.text = "";

        equipButton.interactable = false;
        useButton.interactable = false;
        dropButton.interactable = false;
    }

    public void EquipSelectedItem()
    {
        if (selectedSlot == null)
            return;

        InventorySlot slot = selectedSlot.GetSlot();

        EquipmentManager.Instance.Equip(slot.item);

        //RefreshEquipmentUI();
    }

    public void UnequipSelectedItem()
    {
        if (selectedSlot == null)
            return;

        InventorySlot slot = selectedSlot.GetSlot();

        EquipmentManager.Instance.Unequip(slot.item);

        //RefreshEquipmentUI();
    }


    private void RefreshEquipmentUI()
    {
        ItemData weapon = EquipmentManager.Instance.GetWeapon();
        ItemData shield = EquipmentManager.Instance.GetShield();

        // Weapon
        if (weapon != null)
        {
            rightHandIcon.enabled = true;
            rightHandIcon.sprite = weapon.icon;
        }
        else
        {
            rightHandIcon.enabled = false;
            rightHandIcon.sprite = null;
        }

        // Shield
        if (shield != null)
        {
            leftHandIcon.enabled = true;
            leftHandIcon.sprite = shield.icon;
        }
        else
        {
            leftHandIcon.enabled = false;
            leftHandIcon.sprite = null;
        }
    }
}