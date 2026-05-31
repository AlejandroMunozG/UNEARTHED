using UnityEngine;

public class WeaponSway : MonoBehaviour
{
    [Header("References")]
    public PlayerStats playerStats;

    [Header("Base Sway Settings")]
    public float intensity = 1f;
    public float smoothness = 10f;

    [Header("Stress Tremor Settings")]
    public float maxStressMultiplier = 4f;
    public float breathingSpeed = 2f;
    public float maxBreathingSpeed = 8f;

    [HideInInspector] public bool isHoldingBreath = false; // The gun script talks to this!

    private Quaternion startRotation;

    private void Start()
    {
        startRotation = transform.localRotation;
        if (playerStats == null) playerStats = FindObjectOfType<PlayerStats>();
    }

    private void Update()
    {
        CalculateSway();
    }

    private void CalculateSway()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * intensity;
        float mouseY = Input.GetAxisRaw("Mouse Y") * intensity;

        float stressPercent = 0f;
        if (playerStats != null) stressPercent = playerStats.currentStress / playerStats.maxStress;

        float currentMultiplier = Mathf.Lerp(1f, maxStressMultiplier, stressPercent);
        float currentBreathingSpeed = Mathf.Lerp(breathingSpeed, maxBreathingSpeed, stressPercent);

        // --- NEW HOLD BREATH LOGIC ---
        // If holding breath, drop the visual shake and mouse drag by 90%!
        if (isHoldingBreath)
        {
            currentMultiplier *= 0.1f;
            mouseX *= 0.2f;
            mouseY *= 0.2f;
        }

        float tremorX = Mathf.Sin(Time.time * currentBreathingSpeed) * (intensity * 0.2f) * currentMultiplier;
        float tremorY = Mathf.Cos(Time.time * currentBreathingSpeed) * (intensity * 0.2f) * currentMultiplier;

        Quaternion rotationX = Quaternion.AngleAxis(-mouseY + tremorY, Vector3.right);
        Quaternion rotationY = Quaternion.AngleAxis(mouseX + tremorX, Vector3.up);

        Quaternion targetRotation = startRotation * rotationX * rotationY;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, smoothness * Time.deltaTime);
    }
}