using UnityEngine;

public class WeaponSway : MonoBehaviour
{
    [Header("References")]
    public PlayerStats playerStats;
    public CharacterController playerController; // THE NEW LINK: Reads player velocity!

    [Header("Base Look Sway")]
    public float intensity = 1f;
    public float smoothness = 10f;

    [Header("Stress Tremor Settings")]
    public float maxStressMultiplier = 4f;
    public float breathingSpeed = 2f;
    public float maxBreathingSpeed = 8f;

    [Header("Movement Bob Settings")]
    public float bobSpeedMultiplier = 2f; // How fast the figure-8 loops
    public float bobIntensity = 0.5f;     // How wide the figure-8 swings

    [Header("Jump/Fall Settings")]
    public float jumpTiltMultiplier = 1.5f; // How much the gun points down/up
    public float maxJumpTilt = 15f;         // Max angle so the gun doesn't break your wrists

    [HideInInspector] public bool isAiming = false;
    [HideInInspector] public bool isHoldingBreath = false;

    private Quaternion startRotation;
    private float bobTimer = 0f;

    private void Start()
    {
        startRotation = transform.localRotation;

        if (playerStats == null) playerStats = FindObjectOfType<PlayerStats>();

        // Automatically find the Character Controller on the main Player object!
        if (playerController == null) playerController = GetComponentInParent<CharacterController>();
    }

    private void Update()
    {
        CalculateSway();
    }

    private void CalculateSway()
    {
        // --- 1. MOUSE SWAY ---
        float mouseX = Input.GetAxisRaw("Mouse X") * intensity;
        float mouseY = Input.GetAxisRaw("Mouse Y") * intensity;

        // --- 2. STRESS TREMORS ---
        float stressPercent = 0f;
        if (playerStats != null) stressPercent = playerStats.currentStress / playerStats.maxStress;

        float currentMultiplier = Mathf.Lerp(1f, maxStressMultiplier, stressPercent);
        float currentBreathingSpeed = Mathf.Lerp(breathingSpeed, maxBreathingSpeed, stressPercent);

        float tremorX = Mathf.Sin(Time.time * currentBreathingSpeed) * (intensity * 0.2f) * currentMultiplier;
        float tremorY = Mathf.Cos(Time.time * currentBreathingSpeed) * (intensity * 0.2f) * currentMultiplier;

        // --- 3. MOVEMENT BOB & JUMP TILT ---
        float flatSpeed = 0f;
        float verticalSpeed = 0f;
        bool isGrounded = true;

        if (playerController != null)
        {
            // Get speed ignoring the Y axis (gravity)
            Vector3 flatVel = new Vector3(playerController.velocity.x, 0, playerController.velocity.z);
            flatSpeed = flatVel.magnitude;

            verticalSpeed = playerController.velocity.y;
            isGrounded = playerController.isGrounded;
        }

        // Figure-8 Bob Timer (Only progresses if moving on the ground!)
        if (isGrounded && flatSpeed > 0.1f)
        {
            bobTimer += Time.deltaTime * flatSpeed * bobSpeedMultiplier;
        }

        float currentBobIntensity = bobIntensity * flatSpeed;
        float bobPitch = Mathf.Sin(bobTimer * 2f) * currentBobIntensity; // Up/Down
        float bobYaw = Mathf.Cos(bobTimer) * currentBobIntensity;        // Left/Right
        float bobRoll = Mathf.Cos(bobTimer) * (currentBobIntensity * 0.5f); // Slight wrist twist

        // Jump Tilt: If jumping (Y goes up), gun points down. If falling, gun floats up.
        float jumpTilt = Mathf.Clamp(-verticalSpeed * jumpTiltMultiplier, -maxJumpTilt, maxJumpTilt);


        // --- 4. ADS & HOLD BREATH DAMPENING ---
        // We must reduce the violent shaking if the player is trying to aim!
        if (isAiming)
        {
            mouseX *= 0.5f; mouseY *= 0.5f;
            bobPitch *= 0.2f; bobYaw *= 0.2f; bobRoll *= 0.2f;
            jumpTilt *= 0.5f;
        }
        if (isHoldingBreath)
        {
            mouseX *= 0.2f; mouseY *= 0.2f;
            tremorX *= 0.1f; tremorY *= 0.1f;
            bobPitch *= 0.1f; bobYaw *= 0.1f; bobRoll *= 0.1f;
            jumpTilt *= 0.2f;
        }

        // --- 5. COMBINE EVERYTHING ---
        Quaternion targetRotation = startRotation * Quaternion.Euler(-mouseY + tremorY + bobPitch + jumpTilt,
                                                     mouseX + tremorX + bobYaw,
                                                     bobRoll);

        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, smoothness * Time.deltaTime);
    }
}