using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WatchUI : MonoBehaviour
{
    [Header("Watch UI Elements")]
    [SerializeField] private GameObject watchUIPanel;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private TextMeshProUGUI healthUI, stressUI, staminaUI, lightUI; 
    private bool isWatchVisible = false;

    private void Start()
    {
        //sets UI off if its not null and is on
        if (watchUIPanel != null) watchUIPanel.SetActive(false);
    }

    private void Update()
    {
        //reads  player input
        if (Input.GetKeyDown(KeyCode.Z)) ToggleWatch();
        if (isWatchVisible) UpdateWatchText();
    }

    private void ToggleWatch()
    {
        //flips bool on/off
        isWatchVisible = !isWatchVisible;
        watchUIPanel.SetActive(isWatchVisible); 
    }

    private void UpdateWatchText()
    {
        //updates text and formats it to not show decimals
        healthUI.text = "HP: " + playerStats.currentHealth.ToString("f0");
        stressUI.text = "STR: " + playerStats.currentStress.ToString("f0");
        staminaUI.text = "ST: " + playerStats.currentStamina.ToString("f0");
        lightUI.text = "BAT: " + playerStats.currentBattery.ToString("f0");
    }

}
