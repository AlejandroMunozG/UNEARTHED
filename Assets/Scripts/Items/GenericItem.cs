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
        public float amount;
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
        // FIX: Find the stats right when we use the item, in case Start() was skipped by the Quick Slot!
        if (playerStats == null)
        {
            playerStats = FindObjectOfType<PlayerStats>();
        }

        foreach (itemEffect effect in effects)
        {
            ApplyEffect(effect);
        }

        Debug.Log("Item used! Destroying object...");
        Destroy(gameObject);
    }

    private void ApplyEffect(itemEffect effect)
    {
        if (effect.amount == 0) return;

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
}