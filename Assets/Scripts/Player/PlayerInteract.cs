using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private Camera playerCam;
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("Hold-to-Consume Settings")]
    [SerializeField] private float timeToHold = 1.0f; // How many seconds to hold 'E'
    private float currentHoldTimer = 0f;
    private bool isHolding = false;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI interactText;

    private Interactable currentTarget;
    private GenericItem consumableTarget; // Remembers if the target is a consumable

    private void Start()
    {
        if (interactText != null) interactText.text = "";
    }

    private void Update()
    {
        LookForItems();
        HandleInteraction();
    }

    private void HandleInteraction()
    {
        if (currentTarget == null) return;

        // 1. The moment you press the key down
        if (Input.GetKeyDown(interactKey))
        {
            if (consumableTarget != null)
            {
                // It's a consumable! Start the hold timer.
                isHolding = true;
                currentHoldTimer = 0f;
            }
            else
            {
                // It's a normal item (like a flashlight). Pick it up instantly!
                currentTarget.PickUp();
                ClearTarget();
            }
        }

        // 2. While you are holding the key down (Only applies to consumables)
        if (Input.GetKey(interactKey) && isHolding)
        {
            currentHoldTimer += Time.deltaTime;

            // If you hold it long enough, USE IT!
            if (currentHoldTimer >= timeToHold)
            {
                Debug.Log("Item Consumed from floor!");
                consumableTarget.UseItem(); // Triggers the GenericItem script
                ClearTarget();
            }
        }

        // 3. If you let go of the key early (Only applies to consumables)
        if (Input.GetKeyUp(interactKey) && isHolding)
        {
            isHolding = false;

            // If you didn't hold it long enough, pick it up instead
            if (currentHoldTimer < timeToHold)
            {
                currentTarget.PickUp();
                ClearTarget();
            }

            currentHoldTimer = 0f;
        }
    }

    private void LookForItems()
    {
        Ray ray = new Ray(playerCam.transform.position, playerCam.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            Interactable interactable = hit.collider.GetComponent<Interactable>();

            if (interactable != null)
            {
                if (currentTarget != interactable)
                {
                    currentTarget = interactable;

                    // Check if this interactable is also a consumable item
                    consumableTarget = currentTarget.GetComponent<GenericItem>();

                    if (interactText != null)
                    {
                        // Dynamically change the UI text!
                        if (consumableTarget != null)
                        {
                            interactText.text = "Press 'E' to Pick Up | Hold 'E' to Consume: " + currentTarget.itemData.itemName;
                        }
                        else
                        {
                            interactText.text = "Press 'E' to Pick Up: " + currentTarget.itemData.itemName;
                        }
                    }
                }
            }
            else
            {
                ClearTarget();
            }
        }
        else
        {
            ClearTarget();
        }
    }

    private void ClearTarget()
    {
        if (currentTarget != null)
        {
            currentTarget = null;
            consumableTarget = null;
            isHolding = false;
            currentHoldTimer = 0f;
            if (interactText != null) interactText.text = "";
        }
    }
}