using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandSway : MonoBehaviour
{
    [Header("Sway Settings")]
    [Tooltip("How much hand moves when looking around")]
    [SerializeField] private float swayMultiplier = 0.05f;
    [Tooltip("How fast the hand snaps back")]
    [SerializeField] private float smooth = 8f;

    private Vector3 initialPosition;

    private void Start()
    {
        //stores hand initial position
        initialPosition = transform.localPosition;
    }

    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * swayMultiplier;
        float mouseY = Input.GetAxis("Mouse Y") * swayMultiplier;

        Vector3 targetPosition = new Vector3(-mouseX, mouseY, 0);

        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition + initialPosition, Time.deltaTime * smooth);
    }


}
