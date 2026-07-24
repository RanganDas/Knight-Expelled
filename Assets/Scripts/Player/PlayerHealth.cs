using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;

    public event Action OnHealthChanged;

    [SerializeField] private int currentHealth;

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
        // Clamp current health if Max Health decreases
        if (currentHealth > stats.MaxHealth)
            currentHealth = stats.MaxHealth;

        OnHealthChanged?.Invoke();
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

        currentHealth = stats.MaxHealth;

        OnHealthChanged?.Invoke();
    }


    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        OnHealthChanged?.Invoke();

        if (currentHealth == 0)
            Die();
    }

    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > stats.MaxHealth)
            currentHealth = stats.MaxHealth;

        OnHealthChanged?.Invoke();
    }

    public void FullHeal()
    {
        currentHealth = stats.MaxHealth;

        OnHealthChanged?.Invoke();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
            TakeDamage(10);

        if (Input.GetKeyDown(KeyCode.J))
            Heal(10);
    }

    private void Die()
    {
        Debug.Log("Player Died");
    }

    public int CurrentHealth => currentHealth;
}