using UnityEngine;
using System;

public class EquipmentManager : MonoBehaviour
{
    public static EquipmentManager Instance;

    [Header("Holders")]
    [SerializeField] private Transform rightHandHolder;
    [SerializeField] private Transform leftHandHolder;

    [Header("Armor Holders")]
    [SerializeField] private Transform helmetHolder;


    [SerializeField] private SkinnedMeshRenderer chestRenderer;
    [SerializeField] private SkinnedMeshRenderer leggingsRenderer;
    [SerializeField] private SkinnedMeshRenderer bootsRenderer;
    [SerializeField] private SkinnedMeshRenderer headRenderer;

    private ItemData equippedWeapon;
    private ItemData equippedShield;

    private GameObject weaponObject;
    private GameObject shieldObject;

    public event Action OnEquipmentChanged;


    private ItemData equippedHelmet;
    private ItemData equippedChest;
    private ItemData equippedLeggings;
    private ItemData equippedBoots; 

    private GameObject helmetObject;
    
    private Mesh defaultChestMesh;
    private Material[] defaultChestMaterials;

    private Mesh defaultLegMesh;
    private Material[] defaultLegMaterials;

    private Mesh defaultBootMesh;
    private Material[] defaultBootMaterials;

    private Mesh defaultHeadMesh;
    private Material[] defaultHeadMaterials;


    private void Start()
    {
        defaultChestMesh = chestRenderer.sharedMesh;
        defaultChestMaterials = chestRenderer.sharedMaterials;

        defaultLegMesh = leggingsRenderer.sharedMesh;
        defaultLegMaterials = leggingsRenderer.sharedMaterials;

        defaultBootMesh = bootsRenderer.sharedMesh;
        defaultBootMaterials = bootsRenderer.sharedMaterials;
    }


    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void Equip(ItemData item)
    {
        if (item == null || !item.canEquip)
            return;

        if (!CanEquip(item))
            return;

        switch (item.equipmentSlot)
        {
            case EquipmentSlot.RightHand:
                EquipWeapon(item);
                break;

            case EquipmentSlot.LeftHand:
                EquipShield(item);
                break;

            case EquipmentSlot.Helmet:
                EquipHelmet(item);
                break;

            case EquipmentSlot.Armor:
                EquipChest(item);
                break;

            case EquipmentSlot.Leggings:
                EquipLeggings(item);
                break;

            case EquipmentSlot.Boots:
                EquipBoots(item);
                break;
        }
    }

    private void EquipWeapon(ItemData item)
    {
        if (weaponObject != null)
            Destroy(weaponObject);

        equippedWeapon = item;

        weaponObject = Instantiate(item.equippedPrefab, rightHandHolder);

        ApplyOffsets(weaponObject, item);

        Debug.Log("Equipped Weapon: " + item.itemName);

        OnEquipmentChanged?.Invoke();

        UpdateEquipLoad();
    }

    private void EquipShield(ItemData item)
    {
        if (shieldObject != null)
            Destroy(shieldObject);

        equippedShield = item;

        shieldObject = Instantiate(item.equippedPrefab, leftHandHolder);

        ApplyOffsets(shieldObject, item);

        Debug.Log("Equipped Shield: " + item.itemName);

        OnEquipmentChanged?.Invoke();

        UpdateEquipLoad();
    }

    private void ApplyOffsets(GameObject obj, ItemData item)
    {
        obj.transform.localPosition = item.handPosition;
        obj.transform.localEulerAngles = item.handRotation;
        obj.transform.localScale = item.handScale;
    }

    public ItemData GetWeapon()
    {
        return equippedWeapon;
    }

    public ItemData GetShield()
    {
        return equippedShield;
    }

    public void UnequipWeapon()
    {
        if (weaponObject != null)
            Destroy(weaponObject);

        weaponObject = null;
        equippedWeapon = null;

        OnEquipmentChanged?.Invoke();

        UpdateEquipLoad();
    }

    public void UnequipShield()
    {
        if (shieldObject != null)
            Destroy(shieldObject);

        shieldObject = null;
        equippedShield = null;

        OnEquipmentChanged?.Invoke();

        UpdateEquipLoad();
    }
    public void Unequip(ItemData item)
    {
        if (item == null)
            return;

        if (item == equippedWeapon)
            UnequipWeapon();

        else if (item == equippedShield)
            UnequipShield();

        else if (item == equippedHelmet)
            UnequipHelmet();

        else if (item == equippedChest)
            UnequipChest();

        else if (item == equippedLeggings)
            UnequipLeggings();

        else if (item == equippedBoots)
            UnequipBoots();
    }

    public bool IsEquipped(ItemData item)
    {
        return item == equippedWeapon ||
               item == equippedShield ||
               item == equippedHelmet ||
               item == equippedChest ||
               item == equippedLeggings ||
               item == equippedBoots;
    }

    private void UpdateEquipLoad()
    {
        float totalWeight = 0;

        if (equippedWeapon != null)
            totalWeight += equippedWeapon.weight;

        if (equippedShield != null)
            totalWeight += equippedShield.weight;

        if (equippedHelmet != null)
            totalWeight += equippedHelmet.weight;

        if (equippedChest != null)
            totalWeight += equippedChest.weight;

        if (equippedLeggings != null)
            totalWeight += equippedLeggings.weight;

        if (equippedBoots != null)
            totalWeight += equippedBoots.weight;

        if (PlayerStats.Instance != null)
            PlayerStats.Instance.SetEquipLoad(totalWeight);
    }

    private bool CanEquip(ItemData item)
    {
        PlayerStats stats = PlayerStats.Instance;

        if (stats == null)
            return false;

        if (stats.Level < item.requiredLevel)
        {
            Debug.Log("Level too low.");
            return false;
        }

        if (stats.Strength < item.requiredStrength)
        {
            Debug.Log("Not enough Strength.");
            return false;
        }

        if (stats.Vigor < item.requiredVigor)
        {
            Debug.Log("Not enough Vigor.");
            return false;
        }

        if (stats.Endurance < item.requiredEndurance)
        {
            Debug.Log("Not enough Endurance.");
            return false;
        }

        return true;
    }


    private void EquipHelmet(ItemData item)
    {
        if (helmetObject != null)
            Destroy(helmetObject);

        equippedHelmet = item;

        helmetObject = Instantiate(item.armorPrefab, helmetHolder);

        OnEquipmentChanged?.Invoke();

        UpdateEquipLoad();
    }

    private void EquipChest(ItemData item)
    {
        equippedChest = item;

        SkinnedMeshRenderer source =
            item.armorPrefab.GetComponentInChildren<SkinnedMeshRenderer>();

        chestRenderer.sharedMesh = source.sharedMesh;
        chestRenderer.sharedMaterials = source.sharedMaterials;

        OnEquipmentChanged?.Invoke();
        UpdateEquipLoad();
    }

    private void EquipLeggings(ItemData item)
    {
        equippedLeggings = item;

        SkinnedMeshRenderer source =
            item.armorPrefab.GetComponentInChildren<SkinnedMeshRenderer>();

        leggingsRenderer.sharedMesh = source.sharedMesh;
        leggingsRenderer.sharedMaterials = source.sharedMaterials;

        OnEquipmentChanged?.Invoke();
        UpdateEquipLoad();
    }

    private void EquipBoots(ItemData item)
    {
        equippedBoots = item;

        SkinnedMeshRenderer source =
            item.armorPrefab.GetComponentInChildren<SkinnedMeshRenderer>();

        bootsRenderer.sharedMesh = source.sharedMesh;
        bootsRenderer.sharedMaterials = source.sharedMaterials;

        OnEquipmentChanged?.Invoke();
        UpdateEquipLoad();
    }



    public ItemData GetHelmet()
    {
        return equippedHelmet;
    }

    public ItemData GetChest()
    {
        return equippedChest;
    }

    public ItemData GetLeggings()
    {
        return equippedLeggings;
    }

    public ItemData GetBoots()
    {
        return equippedBoots;
    }


    public void UnequipHelmet()
    {
        if (helmetObject != null)
            Destroy(helmetObject);

        helmetObject = null;
        equippedHelmet = null;

        OnEquipmentChanged?.Invoke();

        UpdateEquipLoad();
    }

    public void UnequipChest()
    {
        chestRenderer.sharedMesh = defaultChestMesh;
        chestRenderer.sharedMaterials = defaultChestMaterials;

        equippedChest = null;

        OnEquipmentChanged?.Invoke();
        UpdateEquipLoad();
    }

    public void UnequipLeggings()
    {
        leggingsRenderer.sharedMesh = defaultLegMesh;
        leggingsRenderer.sharedMaterials = defaultLegMaterials;

        equippedLeggings = null;

        OnEquipmentChanged?.Invoke();
        UpdateEquipLoad();
    }

    public void UnequipBoots()
    {
        bootsRenderer.sharedMesh = defaultBootMesh;
        bootsRenderer.sharedMaterials = defaultBootMaterials;

        equippedBoots = null;

        OnEquipmentChanged?.Invoke();
        UpdateEquipLoad();
    }
}