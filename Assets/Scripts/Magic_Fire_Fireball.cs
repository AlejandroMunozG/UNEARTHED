using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Magic_Fire_Fireball : MonoBehaviour, ISpell
{
    [Header("Fireball Travel Settings")]
    [SerializeField] private Transform objTransform;
    [SerializeField] private Vector3 startPos;
    [SerializeField] private float rotateSpeed = 40f;
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private float projectileRange = 50f;
    [SerializeField] private GameObject explosion;
    [SerializeField] private Transform spawnPoint;

    [Header("Fireball Damage Settings")]
    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField] private LayerMask enemyLayers;
    [SerializeField] private float damageAmt = 50f;
    [SerializeField] private float magicCastAmount = 10f;

    // Fulfills the ISpell interface requirement
    public float MagicCastAmount => magicCastAmount;

    private void Start()
    {
        startPos = transform.position;
    }

    private void FixedUpdate()
    {
        float distanceTraveled = Vector3.Distance(startPos, transform.position);

        // rotates obj
        if (objTransform != null)
        {
            objTransform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
        }

        // moves obj
        transform.Translate(Vector3.forward * projectileSpeed * Time.deltaTime);

        if (distanceTraveled >= projectileRange)
        {
            Explosion();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if ((enemyLayers.value & (1 << other.gameObject.layer)) > 0)
        {
            Debug.Log("Hit Enemy");

            // ADD ENEMY DAMAGE

            Explosion();
        }

        if ((obstacleLayers.value & (1 << other.gameObject.layer)) > 0)
        {
            Debug.Log("Obstacle hit!");

            Explosion();
        }
    }

    private void Explosion()
    {
        if (explosion != null && spawnPoint != null)
        {
            Instantiate(explosion, spawnPoint.position, transform.rotation);
        }

        Destroy(gameObject);
    }
}