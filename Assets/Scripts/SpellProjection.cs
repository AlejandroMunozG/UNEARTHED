using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpellProjection : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float travelSpeed = 20f;
    [SerializeField] private float lifeTime = 5f;

    [Header("Visuals")]
    [SerializeField] private GameObject impactEffectPrefab;

    private float damage;

    public void Setup(float damageValue)
    {
        damage = damageValue;
    }

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * travelSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Hit " + other.name + " for " + damage + " damage!");
        }

        if(impactEffectPrefab != null)
        {
            Instantiate(impactEffectPrefab, transform.position, transform.rotation);
        }

        Destroy(gameObject);
    }
}
