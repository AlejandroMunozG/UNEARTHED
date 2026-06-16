using System.Collections.Generic;
using UnityEngine;

public class VialProjectile : MonoBehaviour
{
    [Header("Explosion Settings")]
    public float explosionRadius = 5f; // Increased for a proper AOE feel
    public float explosionDamage = 50f;
    public float explosionForce = 500f; // Makes loose objects fly away

    private void OnCollisionEnter(Collision collision)
    {
        // Trigger the explosion math the exact moment it touches anything
        Explode();

        // Destroy the physical glass vial immediately
        Destroy(gameObject);
    }

    private void Explode()
    {
        Debug.Log("Vial exploded!");

        // Draw an invisible sphere and grab EVERY collider caught inside it
        Collider[] collidersInBlast = Physics.OverlapSphere(transform.position, explosionRadius);

        // Create lists so we don't accidentally damage the same person twice 
        // if the blast hits both their arm and their chest colliders!
        List<EnemyStats> hitEnemies = new List<EnemyStats>();
        bool playerHit = false;

        foreach (Collider nearbyObject in collidersInBlast)
        {
            // 1. CHECK FOR ENEMIES
            // We use 'GetComponentInParent' just in case the collider is on a limb, but the script is on the root object
            EnemyStats enemy = nearbyObject.GetComponentInParent<EnemyStats>();

            // If we found an enemy, and they aren't on our "already hit" list...
            if (enemy != null && !hitEnemies.Contains(enemy))
            {
                enemy.TakeDamage(explosionDamage);
                hitEnemies.Add(enemy); // Add them to the list so they don't get hit again
            }

            // 2. CHECK FOR THE PLAYER
            PlayerStats player = nearbyObject.GetComponentInParent<PlayerStats>();

            if (player != null && !playerHit)
            {
                player.DecreaseHealth(explosionDamage);
                Debug.Log("WARNING: Player caught in their own blast!");
                playerHit = true; // Mark player as hit so they don't take double damage
            }

            // 3. APPLY PHYSICS PUSH TO LOOSE OBJECTS
            Rigidbody rb = nearbyObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
            }
        }
    }
}