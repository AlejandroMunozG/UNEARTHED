using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flashlight : MonoBehaviour
{
    [Header("Flashlight Settings")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Light lightSource;
    [SerializeField] private float batterDrain = 2f;
    [SerializeField] private KeyCode toggleKey = KeyCode.F;

    [Header("State (For the Code to Read)")]
    public bool isEquipped = false; // THE LOCK: Must be true for the player to use it!

    private bool isLightOn = false;

    private void Start()
    {
        if (playerStats == null)
        {
            playerStats = FindObjectOfType<PlayerStats>();
        }

        if (lightSource == null) lightSource = GetComponent<Light>();

        TurnOff();
    }

    private void Update()
    {
        // 1. If the flashlight is sitting on the floor, stop right here.
        // Don't listen to the 'F' key, and don't drain the battery!
        if (!isEquipped) return;

        // 2. Checks battery toggle (Only runs if equipped!)
        if (Input.GetKeyDown(toggleKey))
        {
            if (isLightOn)
            {
                TurnOff();
            }
            else if (playerStats.currentBattery > 0)
            {
                TurnOn();
            }
        }

        // 3. Drains battery logic
        if (isLightOn)
        {
            DrainBattery();
        }
    }

    private void TurnOn()
    {
        isLightOn = true;
        lightSource.enabled = true;
    }

    private void TurnOff()
    {
        isLightOn = false;
        lightSource.enabled = false;
    }

    private void DrainBattery()
    {
        playerStats.DecreaseBattery(batterDrain * Time.deltaTime);

        if (playerStats.currentBattery <= 0)
        {
            TurnOff();
        }
    }

    // This catches the SendMessage from the InventoryManager!
    public void SetEquiped(bool state)
    {
        isEquipped = state; // FIXED: Now it matches the variable at the top perfectly!
    }
}