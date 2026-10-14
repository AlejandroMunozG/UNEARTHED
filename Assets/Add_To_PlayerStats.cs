using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Add_To_PlayerStats : MonoBehaviour
{
    [Header("Item Settings")]
    [SerializeField] private bool magic;
    [SerializeField] private bool health;
    [SerializeField] private float amountAdded;

    [SerializeField] private bool magicPicked;

    [Header("Render Settings")]
    [SerializeField] private SpriteRenderer render;
    [SerializeField] private Sprite healthSprite;
    [SerializeField] private Sprite magicSprite;

    private void Start()
    {
        if (!magic) magicPicked = false;
        else if (magic) magicPicked = true;

        if (magicPicked) render.sprite = magicSprite;
        else if (!magicPicked) render.sprite = healthSprite;
    }



    private void OnTriggerEnter(Collider other)
    {
        if(other.GetComponentInParent<PlayerStats>() != null)
        {
            PlayerStats stats = other.GetComponentInParent<PlayerStats>();

            if (magicPicked) stats.AddMagic(amountAdded);
            else if (!magicPicked) stats.AddHealth(amountAdded);
            else Debug.Log("Nothing Picked!");

            Destroy(gameObject);
        }
    }
}
