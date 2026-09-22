using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MagicBallSpin : MonoBehaviour
{
    [Header("Ball Spin Settings")]
    [SerializeField] private Transform objTransform;
    [SerializeField] private float rotateSpeed = 40f;

    private void Start()
    {
        objTransform = GetComponentInParent<Transform>();

        if (objTransform == null)
        {
            Debug.LogError("MagicBallSpin/objTransform == NULL");
        }
    }

    private void FixedUpdate()
    {
        objTransform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
    }
}
