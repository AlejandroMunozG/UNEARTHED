using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCaster : MonoBehaviour
{
    [Header("Cast Options")]
    [SerializeField] private Camera mainCam;
    [SerializeField] private MagicTemplate magicTemplate;
    [SerializeField] private Transform castPoint;
    [SerializeField] private KeyCode fireButton;

    private float nextTimeCanFire = 0f;

    private void Update()
    {
        if(magicTemplate.castStyle == MagicTemplate.CastStyle.SingleFire)
        {
            if (Input.GetKeyDown(fireButton))
            {
                TryCastMagic();
            }
        }
        else
        {
            if (Input.GetKey(fireButton))
            {
                TryCastMagic();
            }
        }
        
    }

    private void TryCastMagic()
    {
        //checks cooldowns
        if (Time.time >= nextTimeCanFire)
        {
            //checks if magic is single or continous
            if (magicTemplate.castStyle == MagicTemplate.CastStyle.SingleFire)
            {
                CastSingleMagic();
            }
            else if (magicTemplate.castStyle == MagicTemplate.CastStyle.Continous)
            {
                CastContinousMagic();
            }
        }
    }

    private void CastSingleMagic()
    {
        //starts cooldown
        nextTimeCanFire = Time.time + magicTemplate.fireRate;

        if (magicTemplate.spellPrefab != null)
        {
            // Calculates the exact rotation to look at the center of the camera
            Quaternion aimRotation = GetAimRotation();

            //spawns the spell using the new aimRotation
            GameObject spawnedSpell = Instantiate(magicTemplate.spellPrefab, castPoint.position, aimRotation);

            // Passes the damage data to the projectile script
            SpellProjection projectileScript = spawnedSpell.GetComponent<SpellProjection>();
            if (projectileScript != null)
            {
                projectileScript.Setup(magicTemplate.damageAmount);
            }
        }

        // debug check
        Debug.Log("Casted: " + magicTemplate.spellName);
    }

    private void CastContinousMagic()
    {
        //starts cooldown
        nextTimeCanFire = Time.time + magicTemplate.fireRate;

        // debug check
        Debug.Log("Starting to cast continously: " + magicTemplate.spellName);

        if (magicTemplate.spellPrefab != null)
        {
            // Calculates the exact rotation to look at the center of the camera
            Quaternion aimRotation = GetAimRotation();

            //spawns the spell using the new aimRotation
            GameObject spawnedSpell = Instantiate(magicTemplate.spellPrefab, castPoint.position, aimRotation);

            // Passes the damage data to the projectile script
            SpellProjection projectileScript = spawnedSpell.GetComponent<SpellProjection>();
            if (projectileScript != null)
            {
                projectileScript.Setup(magicTemplate.damageAmount);
            }
        }

        Debug.Log("Casting Continously: " + magicTemplate.spellName + " has ended!");
    }

    // Helper method to shoot a ray from the camera and calculate the correct angle
    private Quaternion GetAimRotation()
    {
        // Shoot the invisible ray from the center of the screen (0.5, 0.5)
        Ray ray = mainCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out hit))
        {
            targetPoint = hit.point; // We hit a wall, floor, or enemy
        }
        else
        {
            targetPoint = ray.GetPoint(100f); // We hit nothing, aim 100 units into the sky
        }

        // Calculate and return the exact rotation needed to look at the target
        Vector3 directionToTarget = targetPoint - castPoint.position;
        return Quaternion.LookRotation(directionToTarget);
    }
}