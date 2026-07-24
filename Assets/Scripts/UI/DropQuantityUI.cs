using TMPro;
using UnityEngine;

public class DropQuantityUI : MonoBehaviour
{
    public static DropQuantityUI Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text amountText;

    private InventorySlot selectedSlot;

    private int amount;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void Open(InventorySlot slot)
    {
        selectedSlot = slot;

        amount = 1;

        UpdateText();

        panel.SetActive(true);
    }

    public void Close()
    {
        panel.SetActive(false);
    }

    void UpdateText()
    {
        amountText.text = amount.ToString();
    }

    public void Increase()
    {
        if (amount < selectedSlot.amount)
        {
            amount++;
            UpdateText();
        }
    }

    public void Decrease()
    {
        if (amount > 1)
        {
            amount--;
            UpdateText();
        }
    }

    public void ConfirmDrop()
    {
        ItemDropper.Instance.Drop(selectedSlot.item, amount);

        InventoryManager.Instance.RemoveItem(selectedSlot.item, amount);

        InventoryUI.Instance.ClearSelection();

        Close();
    }
}