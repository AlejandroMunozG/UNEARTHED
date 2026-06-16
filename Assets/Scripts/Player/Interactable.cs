using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Interactable : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float interactRange = 3f;
    public KeyCode interactKey = KeyCode.E;

    [Header("Tap vs Hold Timing")]
    public float holdTimeToConsume = 0.3f;
    private float currentHoldTimer = 0f;
    private bool isInteracting = false;

    [Header("Throwing Settings")]
    public float throwForce = 15f;
    public KeyCode throwKey = KeyCode.Mouse0;

    [Header("References")]
    public PlayerStats playerStats;
    public Transform throwLocation;
    public LeftHandController leftHandController;
    private Camera cam;

    public TMP_Text interactText;

    private ConsumableItem targetConsumable;
    private ToolPickup targetToolPickup;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (playerStats == null) playerStats = GetComponentInParent<PlayerStats>();
        if (interactText != null) interactText.text = "";
    }

    void Update()
    {
        HandleUIAndTargeting();
        HandleInteractionInput();
        HandleThrowingInput();
    }

    private void HandleUIAndTargeting()
    {
        if (isInteracting) return;

        RaycastHit hit;
        ConsumableItem hoveredItem = null;
        ToolPickup hoveredTool = null;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, interactRange))
        {
            hoveredItem = hit.collider.GetComponent<ConsumableItem>();
            hoveredTool = hit.collider.GetComponent<ToolPickup>();
        }

        if (hoveredTool != null)
        {
            interactText.text = "Press [E] to Pick Up " + hoveredTool.toolName;
            targetToolPickup = hoveredTool;
            targetConsumable = null;
        }
        else if (hoveredItem != null)
        {
            if (hoveredItem.canBeThrown)
            {
                interactText.text = "Hold [E] to Consume\nPress [E] to Pick Up";
            }
            else
            {
                interactText.text = "Hold [E] to Consume";
            }

            targetConsumable = hoveredItem;
            targetToolPickup = null;
        }
        else
        {
            interactText.text = "";
            targetConsumable = null;
            targetToolPickup = null;
        }
    }

    private void HandleInteractionInput()
    {
        if (Input.GetKeyDown(interactKey))
        {
            if (targetToolPickup != null && leftHandController != null)
            {
                targetToolPickup.PickUpTool(leftHandController);
                interactText.text = "";
                targetToolPickup = null;
                return;
            }

            if (targetConsumable != null)
            {
                isInteracting = true;
                currentHoldTimer = 0f;
                interactText.text = "";
            }
        }

        if (Input.GetKey(interactKey) && isInteracting && targetConsumable != null)
        {
            currentHoldTimer += Time.deltaTime;

            if (currentHoldTimer >= holdTimeToConsume)
            {
                targetConsumable.Consume(playerStats);
                ResetInteraction();
            }
        }

        if (Input.GetKeyUp(interactKey) && isInteracting && targetConsumable != null)
        {
            if (targetConsumable.canBeThrown && throwLocation.childCount == 0)
            {
                targetConsumable.EquipForThrowing(throwLocation);

                // Let the stats script know our hands are now full
                playerStats.isHoldingThrowable = true;
            }
            else if (!targetConsumable.canBeThrown)
            {
                targetConsumable.Consume(playerStats);
            }
            else
            {
                Debug.Log("Hands are full! Can't pick up.");
            }

            ResetInteraction();
        }
    }

    private void HandleThrowingInput()
    {
        if (throwLocation.childCount > 0 && Input.GetKeyDown(throwKey))
        {
            Transform equippedItem = throwLocation.GetChild(0);
            equippedItem.SetParent(null);

            Collider col = equippedItem.GetComponent<Collider>();
            if (col != null) col.enabled = true;

            Rigidbody rb = equippedItem.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.AddForce(cam.transform.forward * throwForce, ForceMode.Impulse);
                rb.AddTorque(new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), Random.Range(-5f, 5f)), ForceMode.Impulse);
            }

            // Let the stats script know our hands are empty again
            playerStats.isHoldingThrowable = false;
        }
    }

    private void ResetInteraction()
    {
        isInteracting = false;
        currentHoldTimer = 0f;
    }
}