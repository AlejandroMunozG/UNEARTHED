using UnityEngine;

public class Tool_Pistol : MonoBehaviour
{
    [Header("References")]
    public PlayerStats stats;

    [Header("Input Settings")]
    public KeyCode useToolKey = KeyCode.Mouse0; // Left Click

    [Header("Independent Battery")]
    public float maxBattery = 100f;
    public float currentBattery = 100f;
    public float costPerShot = 20f;

    void Update()
    {
        HandleShooting();
        HandleReload();
    }

    private void HandleShooting()
    {
        // Only shoot if Left Click is pressed AND we are not holding a heavy object
        if (Input.GetKeyDown(useToolKey) && !stats.isHoldingThrowable)
        {
            if (currentBattery >= costPerShot)
            {
                currentBattery -= costPerShot;
                Debug.Log("BANG! Pistol battery remaining: " + currentBattery);
            }
            else
            {
                Debug.Log("Click! Pistol needs a new vial.");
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
                Debug.Log("Pistol Reloaded! Vials left: " + stats.currentVials);
            }
            else
            {
                Debug.Log("Can't reload pistol.");
            }
        }
    }
}