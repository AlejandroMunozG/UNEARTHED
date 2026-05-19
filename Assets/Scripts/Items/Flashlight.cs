using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flashlight : MonoBehaviour
{
    [Header("Flashlight Settings")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Light lightSource;
    [SerializeField] private float batterDrain = 2f; // per second btw
    [SerializeField] private KeyCode toggleKey = KeyCode.F;

    private bool isLightOn = false;

    private void Start()
    {
        // grabs light from object
        if (lightSource == null) lightSource = GetComponent<Light>();

        //starts off
        TurnOff();
    }

    private void Update()
    {
        //checks battery toggle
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

        //drains battery logic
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
        // Use your new centralized function to drain it smoothly
        playerStats.DecreaseBattery(batterDrain * Time.deltaTime);

        // Force the light off if it dies
        if (playerStats.currentBattery <= 0)
        {
            TurnOff();
        }
    }

}
