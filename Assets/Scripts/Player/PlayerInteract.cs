using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // 1. We need this to talk to TextMeshPro UI!

public class PlayerInteract : MonoBehaviour
{
    [Header("Interaction Settings")]
    [SerializeField] private Camera playerCam;
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI interactText; // 2. Drag your UI Text here

    private Interactable currentTarget;

    private void Start()
    {
        // Make sure the text is completely blank when the game starts
        if (interactText != null) interactText.text = "";
    }

    private void Update()
    {
        LookForItems();

        if (Input.GetKeyDown(interactKey) && currentTarget != null)
        {
            currentTarget.PickUp();
            currentTarget = null;

            // 3. Clear the text immediately after picking it up!
            if (interactText != null) interactText.text = "";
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
                    Debug.Log("Press 'E' to pick up: " + currentTarget.itemData.itemName);

                    // 4. Update the actual UI text on the screen
                    if (interactText != null)
                    {
                        interactText.text = "Press 'E' to pick up: " + currentTarget.itemData.itemName;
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

    // A handy helper function to keep the code clean
    private void ClearTarget()
    {
        if (currentTarget != null)
        {
            currentTarget = null;
            if (interactText != null) interactText.text = ""; // Erase the text when looking away
        }
    }
}