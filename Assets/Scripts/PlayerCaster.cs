using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCaster : MonoBehaviour
{
    [Header("Cast Options")]
    [SerializeField] private Camera mainCam;
    [SerializeField] private MagicTemplate magicTemplate;
    [SerializeField] private Transform castPoint;
    [SerializeField] private Animator animator;

    private float nextTimeCanFire = 0f;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Mouse click detected!"); // Add this line!
            nextTimeCanFire = Time.time + magicTemplate.fireRate;
            animator.SetTrigger("Fire");
        }

        
    }

    // 2. This method MUST be public so the Animation Event can see it!
    public void SpawnMagicEvent()
    {
        if (magicTemplate.castStyle == MagicTemplate.CastStyle.SingleFire)
        {
            CastSingleMagic();
        }
        else if (magicTemplate.castStyle == MagicTemplate.CastStyle.Continous)
        {
            CastContinousMagic();
        }
    }

    private void CastSingleMagic()
    {
        if (magicTemplate.spellPrefab != null)
        {
            Quaternion aimRotation = GetAimRotation();
            GameObject spawnedSpell = Instantiate(magicTemplate.spellPrefab, castPoint.position, aimRotation);

            SpellProjection projectileScript = spawnedSpell.GetComponent<SpellProjection>();
            if (projectileScript != null)
            {
                projectileScript.Setup(magicTemplate.damageAmount);
            }
        }

        Debug.Log("Casted: " + magicTemplate.spellName);
        animator.SetTrigger("Done");
    }

    private void CastContinousMagic()
    {
        Debug.Log("Starting to cast continously: " + magicTemplate.spellName);

        if (magicTemplate.spellPrefab != null)
        {
            Quaternion aimRotation = GetAimRotation();
            GameObject spawnedSpell = Instantiate(magicTemplate.spellPrefab, castPoint.position, aimRotation);

            SpellProjection projectileScript = spawnedSpell.GetComponent<SpellProjection>();
            if (projectileScript != null)
            {
                projectileScript.Setup(magicTemplate.damageAmount);
            }
        }

        Debug.Log("Casting Continously: " + magicTemplate.spellName + " has ended!");
    }

    private Quaternion GetAimRotation()
    {
        Ray ray = mainCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out hit))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = ray.GetPoint(100f);
        }

        Vector3 directionToTarget = targetPoint - castPoint.position;
        return Quaternion.LookRotation(directionToTarget);
    }
}