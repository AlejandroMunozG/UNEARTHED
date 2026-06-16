using UnityEngine;

public class Tool_VialThrower : MonoBehaviour
{
    [Header("References")]
    public PlayerStats stats;
    public GameObject vialProjectilePrefab;
    public Transform throwPoint;

    [Header("Input Settings")]
    public KeyCode useToolKey = KeyCode.Mouse0; // Left Click

    [Header("Throw Settings")]
    public float throwForce = 15f;

    void Update()
    {
        // Only throw if Left Click is pressed AND we are not holding a heavy object
        if (Input.GetKeyDown(useToolKey) && !stats.isHoldingThrowable)
        {
            TryThrowVial();
        }
    }

    private void TryThrowVial()
    {
        if (stats.currentVials > 0)
        {
            stats.currentVials--;
            Debug.Log("Threw a vial! Vials left: " + stats.currentVials);

            if (vialProjectilePrefab != null && throwPoint != null)
            {
                GameObject thrownVial = Instantiate(vialProjectilePrefab, throwPoint.position, throwPoint.rotation);
                Rigidbody rb = thrownVial.GetComponent<Rigidbody>();

                if (rb != null)
                {
                    rb.AddForce(throwPoint.forward * throwForce, ForceMode.Impulse);
                    rb.AddTorque(new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), Random.Range(-5f, 5f)), ForceMode.Impulse);
                }
            }
        }
        else
        {
            Debug.Log("Out of vials! Can't throw.");
        }
    }
}