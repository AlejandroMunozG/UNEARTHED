using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenericItem : MonoBehaviour
{
    public enum StatType
    {
        Health,
        Stress,
        Stamina,
        Battery
    }

    [System.Serializable]
    public struct itemEffect
    {
        public StatType statToChange;
        public float amount; // You can type positive or negative numbers in the inspector!
    }

    [Header("Item Effects")]
    public List<itemEffect> effects = new List<itemEffect>();

    [SerializeField] private PlayerStats playerStats;

    private void Start()
    {
        if (playerStats == null)
        {
            playerStats = FindObjectOfType<PlayerStats>();
        }
    }

    public void UseItem()
    {
        foreach (itemEffect effect in effects)
        {
            ApplyEffect(effect);
        }

        Debug.Log("Item used! Destroying object...");
        Destroy(gameObject);
    }

    private void ApplyEffect(itemEffect effect)
    {
        // If the amount is 0, skip it to save processing power
        if (effect.amount == 0) return;

        // Mathf.Abs turns a negative number (like -20) into a positive number (20)
        // We do this so your Decrease functions subtract correctly!
        float absoluteAmount = Mathf.Abs(effect.amount);

        switch (effect.statToChange)
        {
            case StatType.Health:
                if (effect.amount > 0) playerStats.IncreaseHealth(absoluteAmount);
                else playerStats.DecreaseHealth(absoluteAmount);
                break;

            case StatType.Stress:
                if (effect.amount > 0) playerStats.IncreaseStress(absoluteAmount);
                else playerStats.DecreaseStress(absoluteAmount);
                break;

            case StatType.Stamina:
                if (effect.amount > 0) playerStats.IncreaseStamina(absoluteAmount);
                else playerStats.DecreaseStamina(absoluteAmount);
                break;

            case StatType.Battery:
                if (effect.amount > 0) playerStats.IncreaseBattery(absoluteAmount);
                else playerStats.DecreaseBattery(absoluteAmount);
                break;
        }
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            UseItem();
        }
    }
}