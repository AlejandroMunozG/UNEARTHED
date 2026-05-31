using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangedWeapon : MonoBehaviour
{
    [Header("Weapon Stats")]
    public float muzzleVelocity = 50f;
    public float fireRate = 0.5f; // Time between shots

    [Header("Accuracy & Spread (Cone of Fire)")]
    public float baseSpread = 2f;
    public float maxStressSpread = 12f;
    public float adsSpreadMultiplier = 0.4f;
    public float breathSpreadMultiplier = 0.05f;

    [Header("Aim Down Sights (ADS) & Zoom")]
    public Vector3 hipfirePosition;
    public Vector3 adsPosition;
    public float aimSpeed = 10f;
    public float staminaDrainRate = 15f;

    // --- NEW ZOOM VARIABLES ---
    public Camera playerCamera;
    public float normalFOV = 60f; // What your camera is normally set to
    public float adsFOV = 40f;    // How far it zooms in (Lower number = tighter zoom)
    public float zoomSpeed = 10f; // How fast the camera zooms

    [Header("References")]
    public GameObject projectilePrefab;
    public Transform muzzlePoint;
    public PlayerStats playerStats;
    public PlayerMovement playerMovementScript;

    [Header("State (Driven by Inventory)")]
    public bool isEquipped = false;

    private float nextTimeToFire = 0f;
    private Interactable interactableScript;
    private WeaponSway weaponSway;

    private bool isAiming = false;
    private bool isHoldingBreath = false;
    private bool wasHoldingBreathLastFrame = false;

    private void Start()
    {
        interactableScript = GetComponent<Interactable>();
        if (playerStats == null) playerStats = FindObjectOfType<PlayerStats>();
        if (playerCamera == null) playerCamera = Camera.main;

        // Grab the specific movement script!
        if (playerMovementScript == null)
        {
            playerMovementScript = FindObjectOfType<PlayerMovement>();
        }
    }

    private void Update()
    {
        if (!isEquipped) return;

        if (weaponSway == null) weaponSway = GetComponentInParent<WeaponSway>();

        // 1. Handle Aiming (Right Click)
        isAiming = Input.GetButton("Fire2");

        // ADD THIS NEW LINE: Tell the sway script we are aiming!
        if (weaponSway != null) weaponSway.isAiming = isAiming;

        // 2. Handle Holding Breath (Shift while aiming)
        if (isAiming && Input.GetKey(KeyCode.LeftShift) && playerStats.currentStamina > 0)
        {
            isHoldingBreath = true;
            playerStats.DecreaseStamina(staminaDrainRate * Time.deltaTime);
        }
        else
        {
            isHoldingBreath = false;
        }

        // 3. Toggle Player Movement & Sway
        if (isHoldingBreath && !wasHoldingBreathLastFrame)
        {
            if (playerMovementScript != null) playerMovementScript.canMove = false; // CHANGED
            if (weaponSway != null) weaponSway.isHoldingBreath = true;
        }
        else if (!isHoldingBreath && wasHoldingBreathLastFrame)
        {
            if (playerMovementScript != null) playerMovementScript.canMove = true;  // CHANGED
            if (weaponSway != null) weaponSway.isHoldingBreath = false;
        }

        wasHoldingBreathLastFrame = isHoldingBreath;

        // 4. Physically move the gun model
        Vector3 targetPosition = isAiming ? adsPosition : hipfirePosition;
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * aimSpeed);

        // --- 5. THE NEW CAMERA ZOOM ---
        if (playerCamera != null)
        {
            float targetFOV = isAiming ? adsFOV : normalFOV;
            playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, Time.deltaTime * zoomSpeed);
        }

        // 6. Listen for Left Click
        if (Input.GetButtonDown("Fire1") && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + fireRate;
            Shoot();
        }
    }

    private void Shoot()
    {
        float stressPercent = 0f;
        if (playerStats != null) stressPercent = playerStats.currentStress / playerStats.maxStress;

        float currentSpread = Mathf.Lerp(baseSpread, maxStressSpread, stressPercent);

        if (isHoldingBreath) currentSpread *= breathSpreadMultiplier;
        else if (isAiming) currentSpread *= adsSpreadMultiplier;

        float xDeviation = Random.Range(-currentSpread, currentSpread);
        float yDeviation = Random.Range(-currentSpread, currentSpread);
        Quaternion deviationRotation = Quaternion.Euler(xDeviation, yDeviation, 0);

        Vector3 shootDirection = deviationRotation * muzzlePoint.forward;

        GameObject bullet = Instantiate(projectilePrefab, muzzlePoint.position, muzzlePoint.rotation);
        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();

        if (bulletRb != null)
        {
            bulletRb.AddForce(shootDirection * muzzleVelocity, ForceMode.Impulse);
        }

        Debug.Log("BANG! Shot fired with a spread of: " + currentSpread);
    }

    public void SetEquiped(bool state)
    {
        isEquipped = state;
        if (interactableScript != null) interactableScript.enabled = !state;

        // Reset everything cleanly if unequipped
        if (!state)
        {
            isAiming = false;
            isHoldingBreath = false;
            transform.localPosition = hipfirePosition;

            // THE FIX: Use the new playerMovementScript and the canMove boolean!
            if (playerMovementScript != null) playerMovementScript.canMove = true;

            // Inside the SetEquiped(!state) reset block:
            if (weaponSway != null)
            {
                weaponSway.isHoldingBreath = false;
                weaponSway.isAiming = false; // Add this line!
            }

            // Instantly snap the camera back to normal so it doesn't get stuck zoomed in!
            if (playerCamera != null) playerCamera.fieldOfView = normalFOV;
        }
    }
}