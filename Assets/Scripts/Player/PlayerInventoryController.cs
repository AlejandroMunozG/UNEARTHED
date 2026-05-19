using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class InventoryController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject inventoryUI;

    // THE FIX: Just one single slot for your master controller script!
    [Header("Player Control Script")]
    [SerializeField] private MonoBehaviour playerControllerScript;

    private bool isInventoryOpen = false;

    private void Start()
    {
        inventoryUI.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleInventory();
        }
    }

    private void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        inventoryUI.SetActive(isInventoryOpen);

        if (isInventoryOpen)
        {
            if (InventoryUI_Builder.Instance != null)
            {
                InventoryUI_Builder.Instance.RefreshAllUI();
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;

            // Cut the power to the player script so you can't move or look
            if (playerControllerScript != null) playerControllerScript.enabled = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;

            // Restore power to the player script
            if (playerControllerScript != null) playerControllerScript.enabled = true;
        }
    }
}