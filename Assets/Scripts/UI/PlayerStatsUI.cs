using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatsUI : MonoBehaviour
{
    [Header("Progression")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text soulsText;

    [Header("Health & Stamina")]
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text staminaText;

    [Header("Attributes")]
    [SerializeField] private TMP_Text vigorText;
    [SerializeField] private TMP_Text enduranceText;
    [SerializeField] private TMP_Text strengthText;

    [Header("Combat")]
    [SerializeField] private TMP_Text attackText;
    [SerializeField] private TMP_Text defenseText;

    [Header("Equipment")]
    

    [SerializeField] private UnityEngine.UI.Slider equipLoadSlider;

    [SerializeField] private TMP_Text equipLoadText;

    private void OnEnable()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnStatsChanged += Refresh;

        if (PlayerHealth.Instance != null)
            PlayerHealth.Instance.OnHealthChanged += Refresh;

        if (PlayerStamina.Instance != null)
            PlayerStamina.Instance.OnStaminaChanged += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnStatsChanged -= Refresh;

        if (PlayerHealth.Instance != null)
            PlayerHealth.Instance.OnHealthChanged -= Refresh;

        if (PlayerStamina.Instance != null)
            PlayerStamina.Instance.OnStaminaChanged -= Refresh;
    }

    public void Refresh()
    {
        PlayerStats stats = PlayerStats.Instance;

        if (stats == null)
            return;

        levelText.text = stats.Level.ToString();
        soulsText.text = stats.Souls.ToString();

        healthText.text = PlayerHealth.Instance.CurrentHealth + " / " + stats.MaxHealth;
        staminaText.text = PlayerStamina.Instance.CurrentStamina + " / " + stats.MaxStamina;

        vigorText.text = stats.Vigor.ToString();
        enduranceText.text = stats.Endurance.ToString();
        strengthText.text = stats.Strength.ToString();

        attackText.text = stats.Attack.ToString();
        defenseText.text = stats.Defense.ToString();

        equipLoadSlider.minValue = 0;
        equipLoadSlider.maxValue = stats.MaxEquipLoad;
        equipLoadSlider.value = stats.CurrentEquipLoad;

        equipLoadText.text = $"{stats.CurrentEquipLoad:0} / {stats.MaxEquipLoad:0}";
    }
}