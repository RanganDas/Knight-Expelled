using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject statsPanel;

    private void Awake()
    {
        Instance = this;
    }

    public void OpenStats()
    {
        inventoryPanel.SetActive(false);
        statsPanel.SetActive(true);
    }

    public void CloseStats()
    {
        statsPanel.SetActive(false);
        inventoryPanel.SetActive(true);
    }
}