using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LootPopupUI : MonoBehaviour
{
    public static LootPopupUI Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemName;
    [SerializeField] private TMP_Text itemDescription;

    private void Awake()
    {
        Instance = this;

        panel.SetActive(false);
    }

    public void Show(ItemData item)
    {
        panel.SetActive(true);

        itemIcon.sprite = item.icon;
        itemName.text = item.itemName;
        itemDescription.text = item.description;
    }

    public void Hide()
    {
        panel.SetActive(false);
    }

    public bool IsOpen()
    {
        return panel.activeSelf;
    }
}