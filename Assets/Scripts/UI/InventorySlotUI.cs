using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    public Image icon;
    public TMP_Text itemName;
    public TMP_Text amountText;

    private InventorySlot slot;

    private Button button;


    [Header("Requirements")]

    [SerializeField] private GameObject requirementPanel;

    [SerializeField] private Image levelIcon;
    [SerializeField] private TMP_Text levelText;

    [SerializeField] private Image strengthIcon;
    [SerializeField] private TMP_Text strengthText;

    [SerializeField] private Image vigorIcon;
    [SerializeField] private TMP_Text vigorText;

    [SerializeField] private Image enduranceIcon;
    [SerializeField] private TMP_Text enduranceText;

    void Awake()
    {
        button = GetComponent<Button>();

        if (button == null)
        {
            Debug.LogError("InventorySlot is missing a Button component!", gameObject);
            return;
        }

        button.onClick.AddListener(OnClick);
    }

    public void Setup(InventorySlot newSlot)
    {
        slot = newSlot;

        icon.sprite = slot.item.icon;
        itemName.text = slot.item.itemName;

        amountText.text = slot.item.stackable
            ? slot.amount.ToString()
            : "";

        if (slot.item.canEquip)
        {
            requirementPanel.SetActive(true);

            levelText.text = slot.item.requiredLevel.ToString();
            strengthText.text = slot.item.requiredStrength.ToString();
            vigorText.text = slot.item.requiredVigor.ToString();
            enduranceText.text = slot.item.requiredEndurance.ToString();
        }
        else
        {
            requirementPanel.SetActive(false);
        }
    }

    void OnClick()
    {
        InventoryUI.Instance.SelectSlot(this);
    }

    public InventorySlot GetSlot()
    {
        return slot;
    }
}