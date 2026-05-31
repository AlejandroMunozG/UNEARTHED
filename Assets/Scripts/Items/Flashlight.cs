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

    [Header("Focus Beam (ADS) Settings")]
    public Vector3 hipPosition;
    public Vector3 focusPosition;
    public float focusSpeed = 10f;

    // Changing the actual light component to simulate a focused beam
    public float normalSpotAngle = 60f;
    public float focusSpotAngle = 30f;
    public float normalIntensity = 2f;
    public float focusIntensity = 4f;

    [Header("State (For the Code to Read)")]
    public bool isEquipped = false;

    private bool isLightOn = false;
    private bool isFocusing = false;

    private Interactable interactableScript;
    private WeaponSway weaponSway;

    private void Start()
    {
        interactableScript = GetComponent<Interactable>();

        if (playerStats == null) playerStats = FindObjectOfType<PlayerStats>();
        if (lightSource == null) lightSource = GetComponent<Light>();

        TurnOff();
    }

    private void Update()
    {
        // 1. If not equipped, do nothing
        if (!isEquipped) return;

        // Grab the sway script dynamically
        if (weaponSway == null) weaponSway = GetComponentInParent<WeaponSway>();

        // 2. Battery Toggle Logic
        if (Input.GetKeyDown(toggleKey))
        {
            if (isLightOn) TurnOff();
            else if (playerStats.currentBattery > 0) TurnOn();
        }

        // 3. Drain Battery
        if (isLightOn)
        {
            DrainBattery();
        }

        // --- 4. THE NEW FOCUS MECHANIC ---
        isFocusing = Input.GetButton("Fire2"); // Right Click

        // Tell the sway script we are focusing so it steadies the trembling!
        if (weaponSway != null) weaponSway.isAiming = isFocusing;

        // Smoothly move the flashlight model to the center of the screen
        Vector3 targetPos = isFocusing ? focusPosition : hipPosition;
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * focusSpeed);

        // Smoothly narrow and brighten the light beam!
        if (lightSource != null)
        {
            float targetAngle = isFocusing ? focusSpotAngle : normalSpotAngle;
            float targetIntensity = isFocusing ? focusIntensity : normalIntensity;

            lightSource.spotAngle = Mathf.Lerp(lightSource.spotAngle, targetAngle, Time.deltaTime * focusSpeed);
            lightSource.intensity = Mathf.Lerp(lightSource.intensity, targetIntensity, Time.deltaTime * focusSpeed);
        }
    }

    private void TurnOn()
    {
        isLightOn = true;
        if (lightSource != null) lightSource.enabled = true;
    }

    private void TurnOff()
    {
        isLightOn = false;
        if (lightSource != null) lightSource.enabled = false;
    }

    private void DrainBattery()
    {
        playerStats.DecreaseBattery(batterDrain * Time.deltaTime);

        if (playerStats.currentBattery <= 0)
        {
            TurnOff();
        }
    }

    public void SetEquiped(bool state)
    {
        isEquipped = state;

        // Turn off the interact prompt when holding it
        if (interactableScript != null) interactableScript.enabled = !state;

        // Cleanly reset everything if dropped or put away
        if (!state)
        {
            isFocusing = false;
            transform.localPosition = hipPosition;

            if (weaponSway != null) weaponSway.isAiming = false;

            if (lightSource != null)
            {
                lightSource.spotAngle = normalSpotAngle;
                lightSource.intensity = normalIntensity;
            }
        }
    }
}