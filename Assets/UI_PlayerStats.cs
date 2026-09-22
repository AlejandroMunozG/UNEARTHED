using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_PlayerStats : MonoBehaviour
{
    [Header("Health Vial")]
    [SerializeField] private Image healthFill;

    [Header("Magic Vial")]
    [SerializeField] private Image magicFill;

    [Header("Stamina Vial")]
    [SerializeField] private Image staminaFill;

    private void OnEnable()
    {
        PlayerStats.OnHealthChanged += UpdateHealthVial;
        PlayerStats.OnMagicChanged += UpdateMagicVial;
        PlayerStats.OnStaminaChanged += UpdateStaminaVial;
    }

    private void OnDisable()
    {
        PlayerStats.OnHealthChanged -= UpdateHealthVial;
        PlayerStats.OnMagicChanged -= UpdateMagicVial;
        PlayerStats.OnStaminaChanged -= UpdateStaminaVial;
    }

    private void UpdateHealthVial(float amount)
    {
        healthFill.fillAmount = amount;
    }

    private void UpdateMagicVial(float amount)
    {
        magicFill.fillAmount = amount;
    }

    private void UpdateStaminaVial(float amount)
    {
        staminaFill.fillAmount = amount;
    }

}
