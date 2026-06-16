using UnityEngine;
using TMPro;

public class ConsumableItem : MonoBehaviour
{
    [Header("Item Info")]
    public string itemName = "Object";
    public bool canBeThrown = true;

    // This determines how many physical vials go into the player's pocket
    public int vialStashAmount = 0;

    [Header("Stat Effects (Use negatives to decrease)")]
    public float healthEffect = 0f;
    public float staminaEffect = 0f;
    public float stressEffect = -20f; // E.g., Wine lowers stress


    // We pass PlayerStats in so the item knows who to heal/damage
    public void Consume(PlayerStats stats)
    {
        Debug.Log("Consumed: " + itemName);

        // Health
        if (healthEffect > 0) stats.IncreaseHealth(healthEffect);
        else if (healthEffect < 0) stats.DecreaseHealth(Mathf.Abs(healthEffect));

        // Stamina
        if (staminaEffect > 0) stats.IncreaseStamina(staminaEffect);
        else if (staminaEffect < 0) stats.DecreaseStamina(Mathf.Abs(staminaEffect));

        // Stress
        if (stressEffect > 0) stats.IncreaseStress(stressEffect);
        else if (stressEffect < 0) stats.DecreaseStress(Mathf.Abs(stressEffect));

        // Vials for the pocket stash
        if (vialStashAmount > 0)
        {
            stats.AddVials(vialStashAmount);
        }

        // Play gulp/crunch audio clip here later

        Destroy(gameObject);
    }

    public void EquipForThrowing(Transform throwLocation)
    {
        Debug.Log("Equipped to throw: " + itemName);

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        transform.SetParent(throwLocation);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }
}