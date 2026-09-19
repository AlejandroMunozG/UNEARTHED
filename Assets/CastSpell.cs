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

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isAttackingLeft)
        {
           
            isAttackingLeft = true;
            animator.SetTrigger("LeftFire");
        }
        else if (Input.GetMouseButtonDown(1) && !isAttackingRight)
        {
            isAttackingRight = true;
            animator.SetTrigger("RightFire");
        }
    }


    private void RightHandAttack()
    {
        Debug.Log("Right CAST!");

        Instantiate(rightHandMagic, rightCastPoint.position, cam.transform.rotation);

    }


    private void LeftHandAttack()
    {
        Debug.Log("Left CAST!");

        Instantiate(leftHandMagic, leftCastPoint.position, cam.transform.rotation);
    }


    private void AnimationEnd()
    {
        isAttackingRight = false;
        isAttackingLeft = false;


        animator.SetTrigger("Done");
    }
}