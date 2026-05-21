using UnityEngine;

public class InventoryController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject inventoryUI;

    [Header("Player Control Script")]
    [SerializeField] private MonoBehaviour playerControllerScript;

    [Header("Quick Slot Controls")]
    public KeyCode quickSlot1Key = KeyCode.Alpha1;
    public KeyCode quickSlot2Key = KeyCode.Alpha2;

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

        // Quick Slots ONLY if the backpack is closed!
        if (!isInventoryOpen)
        {
            if (Input.GetKeyDown(quickSlot1Key)) InventoryManager.Instance.UseQuickSlot(1);
            if (Input.GetKeyDown(quickSlot2Key)) InventoryManager.Instance.UseQuickSlot(2);
        }
    }

    private void ToggleInventory()
    {
        isInventoryOpen = !isInventoryOpen;
        inventoryUI.SetActive(isInventoryOpen);

        if (isInventoryOpen)
        {
            if (InventoryUI_Builder.Instance != null) InventoryUI_Builder.Instance.RefreshAllUI();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0f;

            if (playerControllerScript != null) playerControllerScript.enabled = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            Time.timeScale = 1f;

            if (playerControllerScript != null) playerControllerScript.enabled = true;
        }
    }
}