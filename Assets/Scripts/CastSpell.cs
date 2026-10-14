using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CastSpell : MonoBehaviour
{
    [SerializeField] private Camera cam;

    [Header("Animation Settings")]
    [SerializeField] private Animator animator;
    [SerializeField] private bool isAttackingLeft, isAttackingRight = false;

    [Header("Cast Settings")]
    [SerializeField] private Transform rightCastPoint;
    [SerializeField] private Transform leftCastPoint;
    [SerializeField] private GameObject rightHandMagic;
    [SerializeField] private GameObject leftHandMagic;

    [Header("Stats Reference")]
    [SerializeField] private PlayerStats playerStats;

    private void Start()
    {
        animator = GetComponent<Animator>();

        if (playerStats == null)
        {
            playerStats = GetComponent<PlayerStats>();
        }
    }

    private void Update()
    {
        // Left Hand Cast
        if (Input.GetMouseButtonDown(0) && !isAttackingLeft)
        {
            float cost = GetSpellCost(leftHandMagic);

            if (playerStats != null && playerStats.CurrentMagic >= cost)
            {             
                animator.SetTrigger("LeftFire");
                isAttackingLeft = true;
            }
            else
            {
                Debug.Log("Not enough magic to cast Left Hand spell!");
            }
        }
        // Right Hand Cast
        else if (Input.GetMouseButtonDown(1) && !isAttackingRight)
        {
            float cost = GetSpellCost(rightHandMagic);

            if (playerStats != null && playerStats.CurrentMagic >= cost)
            {
                animator.SetTrigger("RightFire");
                isAttackingRight = true;
            }
            else
            {
                Debug.Log("Not enough magic to cast Right Hand spell!");
            }
        }
    }

    private void RightHandAttack()
    {
        float cost = GetSpellCost(rightHandMagic);

        if (playerStats != null)
        {
            playerStats.MinusMagic(cost);
        }

        Debug.Log("Right CAST!");
        Instantiate(rightHandMagic, rightCastPoint.position, cam.transform.rotation);
    }

    private void LeftHandAttack()
    {
        float cost = GetSpellCost(leftHandMagic);

        if (playerStats != null)
        {
            playerStats.MinusMagic(cost);
        }

        Debug.Log("Left CAST!");
        Instantiate(leftHandMagic, leftCastPoint.position, cam.transform.rotation);
    }

    private float GetSpellCost(GameObject spellPrefab)
    {
        if (spellPrefab == null) return 0f;

        ISpell spell = spellPrefab.GetComponent<ISpell>();
        return spell != null ? spell.MagicCastAmount : 0f;
    }

    private void AnimationEnd()
    {
        isAttackingRight = false;
        isAttackingLeft = false;

        animator.SetTrigger("Done");
    }
}