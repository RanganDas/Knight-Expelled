using System;
using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    public static PlayerStamina Instance;

    public event Action OnStaminaChanged;

    [SerializeField] private int currentStamina;

    [SerializeField] private float regenRate = 20f;

    private PlayerStats stats;


    private void OnEnable()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnStatsChanged += OnStatsChanged;
    }

    private void OnDisable()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnStatsChanged -= OnStatsChanged;
    }

    private void OnStatsChanged()
    {
        if (currentStamina > stats.MaxStamina)
            currentStamina = stats.MaxStamina;

        OnStaminaChanged?.Invoke();
    }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        stats = PlayerStats.Instance;

        currentStamina = stats.MaxStamina;

        OnStaminaChanged?.Invoke();
    }

    private void Update()
    {
        Regenerate();
    }

    private void Regenerate()
    {
        if (currentStamina >= stats.MaxStamina)
            return;

        currentStamina += Mathf.RoundToInt(regenRate * Time.deltaTime);

        if (currentStamina > stats.MaxStamina)
            currentStamina = stats.MaxStamina;

        OnStaminaChanged?.Invoke();
    }

    public bool UseStamina(int amount)
    {
        if (currentStamina < amount)
            return false;

        currentStamina -= amount;

        OnStaminaChanged?.Invoke();

        return true;
    }

    public void RestoreFull()
    {
        currentStamina = stats.MaxStamina;

        OnStaminaChanged?.Invoke();
    }

    public int CurrentStamina => currentStamina;
}