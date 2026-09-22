using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class PlayerStats : MonoBehaviour
{
    public static event Action<float> OnHealthChanged;
    public static event Action<float> OnMagicChanged;
    public static event Action<float> OnStaminaChanged;

    [Header("Player Health Settings")]
    [SerializeField] private float health = 100f;
    [SerializeField] private float maxHealth = 100f;

    [Header("Player Magic Settings")]
    [SerializeField] private float magic = 100f;
    [SerializeField] private float maxMagic = 100f;
    public float CurrentMagic => magic;

    [Header("Player Stamina Settings")]
    [SerializeField] private float stamina = 100f;
    [SerializeField] private float maxstamina = 100f;

    private void Awake()
    {
        health = maxHealth;
        magic = maxMagic;
        stamina = maxstamina;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(health / maxHealth);
        OnMagicChanged?.Invoke(magic / maxMagic);
        OnStaminaChanged?.Invoke(stamina / maxstamina);
    }

    // Health
    public void AddHealth(float amount)
    {
        health = Mathf.Clamp(health + amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(health / maxHealth);
    }

    public void MinusHealth(float amount)
    {
        health = Mathf.Clamp(health - amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(health / maxHealth);

        if (health <= 0f) RestartGame();
    }

    // Magic
    public void AddMagic(float amount)
    {
        magic = Mathf.Clamp(magic + amount, 0f, maxMagic);
        OnMagicChanged?.Invoke(magic / maxMagic);
    }

    public void MinusMagic(float amount)
    {
        magic = Mathf.Clamp(magic - amount, 0f, maxMagic);
        OnMagicChanged?.Invoke(magic / maxMagic);
    }

    // Stamina
    public void AddStamina(float amount)
    {
        stamina = Mathf.Clamp(stamina + amount, 0f, maxstamina);
        OnStaminaChanged?.Invoke(stamina / maxstamina);
    }

    public void MinusStamina(float amount)
    {
        stamina = Mathf.Clamp(stamina - amount, 0f, maxstamina);
        OnStaminaChanged?.Invoke(stamina / maxstamina);
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}