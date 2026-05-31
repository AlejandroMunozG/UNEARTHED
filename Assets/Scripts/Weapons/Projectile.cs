using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public float damage = 25f;
    public float lifeTime = 5f;

    private void Start()
    {
        //failsafe obj remover
        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        TargetEnemy enemy = collision.gameObject.GetComponent<TargetEnemy>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        //play sound / impact

        Destroy(gameObject);

    }



}
