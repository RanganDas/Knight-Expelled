using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private Image healthFill;

    [Header("Stamina")]
    [SerializeField] private Image staminaFill;

    private void Start()
    {
        PlayerHealth.Instance.OnHealthChanged += RefreshHealth;
        PlayerStamina.Instance.OnStaminaChanged += RefreshStamina;
        PlayerStats.Instance.OnStatsChanged += RefreshAll;

        RefreshAll();
    }

    private void OnDisable()
    {
        if (PlayerHealth.Instance != null)
            PlayerHealth.Instance.OnHealthChanged -= RefreshHealth;

        if (PlayerStamina.Instance != null)
            PlayerStamina.Instance.OnStaminaChanged -= RefreshStamina;

        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnStatsChanged -= RefreshAll;
    }

    private void RefreshAll()
    {
        RefreshHealth();
        RefreshStamina();
    }

    private void RefreshHealth()
    {
        if (PlayerHealth.Instance == null ||
            PlayerStats.Instance == null ||
            healthFill == null)
            return;

        float current = PlayerHealth.Instance.CurrentHealth;
        float max = PlayerStats.Instance.MaxHealth;

        healthFill.fillAmount = current / max;
    }

    private void RefreshStamina()
    {
        if (PlayerStamina.Instance == null ||
            PlayerStats.Instance == null ||
            staminaFill == null)
            return;

        float current = PlayerStamina.Instance.CurrentStamina;
        float max = PlayerStats.Instance.MaxStamina;

        staminaFill.fillAmount = current / max;
    }
}