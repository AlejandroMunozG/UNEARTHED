using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;

    [Header("State")]
    public bool canMove = true; // THE NEW LOCK: Controls WASD and Jumping!

    [Header("Stats Integration")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private float staminaDrainRate = 15f;
    [SerializeField] private float jumpStaminaDrainAmount = 20f;

    [Header("Movement Speeds")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float crouchSpeed = 2f;
    private float currentSpeed;

    [Header("Jumping")]
    [SerializeField] private float jumpHeight = 1.0f;
    [SerializeField] private float tiredJumpHeight = 1.0f;

    [Header("Gravity & Physics")]
    [SerializeField] private float gravity = -19.62f;
    private Vector3 velocity;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded;

    [Header("Mouse Look Settings")]
    [SerializeField] private float mouseSensitivity = 2f;
    private float xRotation = 0f;

    [Header("Crouch Smooth Settings")]
    [SerializeField] private float standingHeight = 2f;
    [SerializeField] private float crouchingHeight = 1f;
    [SerializeField] private float crouchSmoothSpeed = 10f;

    [Header("Camera Setup")]
    [SerializeField] private Transform playerCam;
    [SerializeField] private float cameraStandingY = 0.8f;
    [SerializeField] private float cameraCrouchingY = 0.1f;

    private bool desiresCrouch = false;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        currentSpeed = walkSpeed;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        // 1. Mouse Look Logic (ALWAYS RUNS)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCam.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // 2. Ground Check (ALWAYS RUNS)
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundLayer);
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -0.5f;
        }

        // 3. Directional Keyboard Movement (LOCKED BY CANMOVE)
        float x = 0f;
        float z = 0f;

        if (canMove)
        {
            // Track Crouching Input
            if (Input.GetKeyDown(KeyCode.LeftControl)) desiresCrouch = true;
            if (Input.GetKeyUp(KeyCode.LeftControl)) desiresCrouch = false;

            x = Input.GetAxis("Horizontal");
            z = Input.GetAxis("Vertical");
        }

        // Are we actually pressing WASD?
        bool isMoving = (Mathf.Abs(x) > 0.1f || Mathf.Abs(z) > 0.1f);

        // Are we holding Shift, moving, NOT crouching, and having stamina?
        bool isSprinting = canMove && Input.GetKey(KeyCode.LeftShift) && isMoving && !desiresCrouch && playerStats.currentStamina > 0;

        if (isSprinting)
        {
            // Drain stamina over time
            playerStats.DecreaseStamina(staminaDrainRate * Time.deltaTime);
        }

        // Apply our speeds based on our current state
        ProcessStanceAndSpeed(isSprinting);

        // Execute horizontal movement
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * currentSpeed * Time.deltaTime);

        // 4. Jumping Logic (LOCKED BY CANMOVE)
        if (canMove && Input.GetButtonDown("Jump") && isGrounded && !desiresCrouch)
        {
            // Check if we have enough stamina for a full jump
            if (playerStats.currentStamina >= jumpStaminaDrainAmount)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            else
            {
                // Not enough stamina: do the tired jump instead
                velocity.y = Mathf.Sqrt(tiredJumpHeight * -2f * gravity);
            }

            // Drain stamina no matter which jump we did!
            playerStats.DecreaseStamina(jumpStaminaDrainAmount);
        }

        // 5. Apply Gravity (ALWAYS RUNS)
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void ProcessStanceAndSpeed(bool isSprinting)
    {
        float targetHeight = desiresCrouch ? crouchingHeight : standingHeight;
        float targetCameraY = desiresCrouch ? cameraCrouchingY : cameraStandingY;

        // Determine the target speed! Crouch overrides sprint.
        float targetSpeed = walkSpeed;
        if (desiresCrouch) targetSpeed = crouchSpeed;
        else if (isSprinting) targetSpeed = sprintSpeed;

        float targetCenterY = desiresCrouch ? -0.5f : 0f;

        // Smoothly interpolate height, speed, and eye level simultaneously
        controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * crouchSmoothSpeed);
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * crouchSmoothSpeed);

        Vector3 newCenter = controller.center;
        newCenter.y = Mathf.Lerp(newCenter.y, targetCenterY, Time.deltaTime * crouchSmoothSpeed);
        controller.center = newCenter;

        Vector3 newCamPos = playerCam.localPosition;
        newCamPos.y = Mathf.Lerp(newCamPos.y, targetCameraY, Time.deltaTime * crouchSmoothSpeed);
        playerCam.localPosition = newCamPos;
    }
}