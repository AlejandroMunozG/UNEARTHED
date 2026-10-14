using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePlayer : MonoBehaviour
{
    public float damage;
    private void OnTriggerStay(Collider other)
    {
        if (other.GetComponentInParent<PlayerStats>() != null)
        {
            PlayerStats stats = other.GetComponentInParent<PlayerStats>();
            stats.MinusHealth(damage * Time.deltaTime);
        }
    }
}
