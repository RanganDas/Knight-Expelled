using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{

    //public int testValue = 5;

    public static PlayerStats Instance;

    public event Action OnStatsChanged;

    [Header("Progression")]
    [SerializeField] private int level = 1;
    [SerializeField] private int souls = 0;

    [Header("Primary Stats")]
    [SerializeField] private int vigor = 10;
    [SerializeField] private int endurance = 10;
    [SerializeField] private int strength = 10;

    [Header("Derived Stats (Read Only)")]
    [SerializeField] private int maxHealth;
    //[SerializeField] private int currentHealth;

    [SerializeField] private int maxStamina;
    //[SerializeField] private int currentStamina;

    [SerializeField] private float maxEquipLoad;

    [SerializeField] private int attack;
    [SerializeField] private int defense;

    [SerializeField] private float currentEquipLoad;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        RecalculateStats();
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            IncreaseVigor();

        if (Input.GetKeyDown(KeyCode.Alpha2))
            IncreaseEndurance();

        if (Input.GetKeyDown(KeyCode.Alpha3))
            IncreaseStrength();
    }

    public void RecalculateStats()
    {
        // Basic formulas (we'll improve these later)
        maxHealth = 100 + (vigor * 10);

        maxStamina = 80 + (endurance * 5);

        maxEquipLoad = 30 + (endurance * 2);

        attack = 10 + (strength * 2);

        defense = 5 + endurance;

        OnStatsChanged?.Invoke();
    }

    public void AddSouls(int amount)
    {
        souls += amount;

        OnStatsChanged?.Invoke();
    }

    public void SpendSouls(int amount)
    {
        souls -= amount;

        if (souls < 0)
            souls = 0;

        OnStatsChanged?.Invoke();
    }

    public void IncreaseVigor()
    {
        vigor++;

        RecalculateStats();
    }

    public void IncreaseEndurance()
    {
        endurance++;

        RecalculateStats();
    }

    public void IncreaseStrength()
    {
        strength++;

        RecalculateStats();
    }

    public void SetEquipLoad(float load)
    {
        currentEquipLoad = load;

        OnStatsChanged?.Invoke();
    }

    #region Getters

    public int Level => level;
    public int Souls => souls;

    public int Vigor => vigor;
    public int Endurance => endurance;
    public int Strength => strength;

    public int MaxHealth => maxHealth;
    //public int CurrentHealth => currentHealth;

    public int MaxStamina => maxStamina;
    //public int CurrentStamina => currentStamina;

    public float MaxEquipLoad => maxEquipLoad;

    public int Attack => attack;
    public int Defense => defense;

    public float CurrentEquipLoad => currentEquipLoad;

    #endregion
}