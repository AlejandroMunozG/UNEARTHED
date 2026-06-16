using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Stress Settings")]
    public float maxStress = 100f;
    public float currentStress;
    [SerializeField] private float stressDecayDelay = 4.0f;
    [SerializeField] private float stressDecayRate = 10f;
    private Coroutine stressCoroutine;
    [SerializeField] private float highStressThreshold = 90f;
    [SerializeField] private float timeBeforeStressDamage = 5f;
    [SerializeField] private float stressDamagePerSecond = 1f;
    private Coroutine stressDamageCoroutine;

    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float currentStamina;
    [SerializeField] private float staminaRegenDelay = 2.0f;
    [SerializeField] private float staminaRegenRate = 15f;
    private Coroutine regenCoroutine;
    [SerializeField] private float levelOneAddStress = 0.05f;
    [SerializeField] private float levelTwoAddStress = 0.01f;
    [SerializeField] private float levelThreeAddStress = 0.1f;

    [Header("Ooze Vials (Reserves)")]
    public int currentVials = 0;

    [Header("Hand States")]
    public bool isHoldingThrowable = false; // Prevents left hand from firing while holding a large item
    public bool isUsingTwoHands = false;

    private void Start()
    {
        currentHealth = maxHealth;
        currentStamina = maxStamina;
        currentStress = 0;
    }

    public void DecreaseHealth(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0) Die();
    }

    public void IncreaseHealth(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
    }

    private void Die()
    {
        Debug.Log("Joe has Died");
    }

    public void IncreaseStress(float amount)
    {
        currentStress += amount;
        if (currentStress > maxStress) currentStress = maxStress;

        CheckStressTiers();

        if (stressCoroutine != null) StopCoroutine(stressCoroutine);
        stressCoroutine = StartCoroutine(DecayStressRoutine());
    }

    public void DecreaseStress(float amount)
    {
        currentStress -= amount;
        if (currentStress < 0) currentStress = 0;

        CheckStressTiers();
    }

    private void CheckStressTiers()
    {
        float stressPercent = (currentStress / maxStress) * 100f;

        if (stressPercent >= highStressThreshold && stressDamageCoroutine == null)
        {
            stressDamageCoroutine = StartCoroutine(StressDamageRoutine());
        }
        else if (stressPercent < highStressThreshold && stressDamageCoroutine != null)
        {
            StopCoroutine(stressDamageCoroutine);
            stressDamageCoroutine = null;
        }
    }

    private IEnumerator StressDamageRoutine()
    {
        yield return new WaitForSeconds(timeBeforeStressDamage);

        while ((currentStress / maxStress) * 100f >= highStressThreshold)
        {
            DecreaseHealth(stressDamagePerSecond * Time.deltaTime);
            yield return null;
        }

        stressDamageCoroutine = null;
    }

    private IEnumerator DecayStressRoutine()
    {
        yield return new WaitForSeconds(stressDecayDelay);

        while (currentStress > 0)
        {
            currentStress -= stressDecayRate * Time.deltaTime;
            if (currentStress < 0) currentStress = 0;

            CheckStressTiers();
            yield return null;
        }
        stressCoroutine = null;
    }

    public void DecreaseStamina(float amount)
    {
        currentStamina -= amount;
        if (currentStamina < 0) currentStamina = 0;

        float staminaPercent = (currentStamina / maxStamina) * 100f;

        if (staminaPercent <= 25f) IncreaseStress(amount * levelThreeAddStress);
        else if (staminaPercent <= 50f) IncreaseStress(amount * levelTwoAddStress);
        else if (staminaPercent <= 75f) IncreaseStress(amount * levelOneAddStress);

        CheckStaminaTiers();

        if (regenCoroutine != null) StopCoroutine(regenCoroutine);
        regenCoroutine = StartCoroutine(RegenStaminaRoutine());
    }

    public void IncreaseStamina(float amount)
    {
        currentStamina += amount;
        if (currentStamina > maxStamina) currentStamina = maxStamina;
        CheckStaminaTiers();
    }

    private void CheckStaminaTiers()
    {
        float staminaPercent = (currentStamina / maxStamina) * 100f;
    }

    private IEnumerator RegenStaminaRoutine()
    {
        yield return new WaitForSeconds(staminaRegenDelay);

        while (currentStamina < maxStamina)
        {
            currentStamina += staminaRegenRate * Time.deltaTime;
            if (currentStamina > maxStamina) currentStamina = maxStamina;
            CheckStaminaTiers();
            yield return null;
        }
        regenCoroutine = null;
    }

    public void AddVials(int amount)
    {
        currentVials += amount;
        Debug.Log("Picked up vial. Total vials: " + currentVials);
    }
}