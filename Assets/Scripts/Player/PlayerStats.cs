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

    [Header("Equipment & Battery Settings")]
    public float maxBattery = 100f;
    public float currentBattery;

    //for later
    public bool isUsingTwoHands = false;


    private void Start()
    {
        //initializes player stats
        currentHealth = maxHealth;
        currentStamina = maxStamina;
        currentBattery = maxBattery;

        currentStress = 0;
    }



    // HEALTH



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
        //add death logic here
    }



    // STRESS



    public void IncreaseStress(float amount)
    {
        currentStress += amount;
        if (currentStress > maxStress) currentStress = maxStress;

        CheckStressTiers();

        //If stress goes up, interrupt his calming down process and restart the timer
        if (stressCoroutine != null) StopCoroutine(stressCoroutine);
        stressCoroutine = StartCoroutine(DecayStressRoutine());
    }

    public void DecreaseStress(float amount)
    {
        currentStress -= amount;
        if (currentStress < 0) currentStress = 0;

        CheckStressTiers();
    }

    //checks stress
    private void CheckStressTiers()
    {
        float stressPercent = (currentStress / maxStress) * 100f;

        
        if (stressPercent >= highStressThreshold && stressDamageCoroutine == null)
        {
            stressDamageCoroutine = StartCoroutine(StressDamageRoutine());
            Debug.Log("Heart rate spiking! Take cover before you take damage!");
        }
        
        else if (stressPercent < highStressThreshold && stressDamageCoroutine != null)
        {
            StopCoroutine(stressDamageCoroutine);
            stressDamageCoroutine = null;
            Debug.Log("Stress returning to safe levels.");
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

    //stress decay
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



    // STAMINA



    public void DecreaseStamina(float amount)
    {
        currentStamina -= amount;
        if (currentStamina < 0) currentStamina = 0;

        //adds stress when stamina drains
        float staminaPercent = (currentStamina / maxStamina) * 100f;

        //Multiply 'amount' by your modular variables so jumping hits hard!
        if (staminaPercent <= 25f) IncreaseStress(amount * levelThreeAddStress);
        else if (staminaPercent <= 50f) IncreaseStress(amount * levelTwoAddStress);
        else if (staminaPercent <= 75f) IncreaseStress(amount * levelOneAddStress);

        //shows tiers
        CheckStaminaTiers();

        //resets regen timer
        if (regenCoroutine != null) StopCoroutine(regenCoroutine);
        regenCoroutine = StartCoroutine(RegenStaminaRoutine());
    }

    public void IncreaseStamina(float amount)
    {
        currentStamina += amount;

        //caps stamina at 0
        if (currentStamina > maxStamina) currentStamina = maxStamina;

        CheckStaminaTiers();
    }

    private void CheckStaminaTiers()
    {
        //checks % of stamina 
        float staminaPercent = (currentStamina / maxStamina) * 100f;
    }

    //delay after stamina is decreased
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



    // BATTERY



    public void DecreaseBattery(float amount)
    {
        currentBattery -= amount;
        if (currentBattery < 0) currentBattery = 0;
    }

    public void IncreaseBattery(float amount)
    {
        currentBattery += amount;
        if (currentBattery > maxBattery) currentBattery = maxBattery;
    }
}
