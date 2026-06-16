using UnityEngine;

public class Tool_Flashlight : MonoBehaviour
{
    [Header("References")]
    public PlayerStats stats;
    public Light spotlight;

    [Header("Input Settings")]
    public KeyCode useToolKey = KeyCode.Mouse0; // Left Click

    [Header("Independent Battery")]
    public float maxBattery = 100f;
    public float currentBattery = 100f;
    public float drainRate = 2f;

    private bool isTurnedOn = true;

    void OnEnable()
    {
        if (spotlight != null) spotlight.enabled = isTurnedOn && currentBattery > 0;
    }

    void Update()
    {
        HandleToggle();
        HandleDrain();
        HandleReload();
    }

    private void HandleToggle()
    {
        // Only click the flashlight if Left Click is pressed AND hands are free
        if (Input.GetKeyDown(useToolKey) && !stats.isHoldingThrowable && currentBattery > 0)
        {
            isTurnedOn = !isTurnedOn;
            if (spotlight != null) spotlight.enabled = isTurnedOn;
        }
    }

    private void HandleDrain()
    {
        if (isTurnedOn && currentBattery > 0)
        {
            currentBattery -= drainRate * Time.deltaTime;

            if (currentBattery <= 0)
            {
                currentBattery = 0;
                isTurnedOn = false;
                if (spotlight != null) spotlight.enabled = false;
                Debug.Log("Flashlight died!");
            }
        }
    }

    private void HandleReload()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (stats.currentVials > 0 && currentBattery < maxBattery)
            {
                stats.currentVials--;
                currentBattery = maxBattery;
                Debug.Log("Flashlight Reloaded! Vials left: " + stats.currentVials);
            }
            else
            {
                Debug.Log("Can't reload flashlight.");
            }
        }
    }
}