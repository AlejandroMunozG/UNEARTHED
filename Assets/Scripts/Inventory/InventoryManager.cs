using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [Header("Main Inventory")]
    public InventoryContainer mainBox;

    [Header("Sub-Inventories")]
    public InventoryContainer smallBox1;
    public InventoryContainer smallBox2;
    public InventoryContainer smallBox3;

    [Header("Quick Slots")]
    public InventoryContainer quickSlot1;
    public InventoryContainer quickSlot2;

    [Header("Player Equipment References")]
    public Transform playerHandPoint;
    public Transform playerDropPoint;

    private GameObject currentlyEquippedModel;
    public InventoryItemInstance currentlyEquippedItem;

    // Master list to check all boxes are in order
    private List<InventoryContainer> allContainers = new List<InventoryContainer>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Initialize individual boxes
        mainBox.Initialize();
        smallBox1.Initialize();
        smallBox2.Initialize();
        smallBox3.Initialize();
        quickSlot1.Initialize();
        quickSlot2.Initialize();

        // Add them to master list
        allContainers.Add(mainBox);
        allContainers.Add(smallBox1);
        allContainers.Add(smallBox2);
        allContainers.Add(smallBox3);
    }

    public bool AddItem(InventoryItemInstance item)
    {
        foreach (InventoryContainer container in allContainers)
        {
            if (container.TryAddItem(item))
            {
                return true;
            }
        }
        return false;
    }

    // --- 1. DROPPING ---
    public void DropItem(InventoryItemInstance item, InventoryContainer container)
    {
        // FIX: If the item we are dropping is the one in our hand, destroy the hand model!
        if (currentlyEquippedItem == item)
        {
            if (currentlyEquippedModel != null) Destroy(currentlyEquippedModel);
            currentlyEquippedItem = null;
        }

        container.RemoveInstance(item);

        if (item.data.objectPrefab != null)
        {
            Instantiate(item.data.objectPrefab, playerDropPoint.position, Quaternion.identity);
        }

        InventoryUI_Builder.Instance.RefreshAllUI();
    }

    // --- 2. EQUIPPING ---
    public void EquipItem(InventoryItemInstance item)
    {
        if (currentlyEquippedModel != null) Destroy(currentlyEquippedModel);

        // Tell the manager to remember we are holding this item
        currentlyEquippedItem = item;

        if (item.data.objectPrefab != null)
        {
            currentlyEquippedModel = Instantiate(item.data.objectPrefab, playerHandPoint);
            currentlyEquippedModel.transform.localPosition = Vector3.zero;
            currentlyEquippedModel.transform.localRotation = Quaternion.identity;

            Collider[] colliders = currentlyEquippedModel.GetComponentsInChildren<Collider>();
            foreach (Collider col in colliders) Destroy(col);

            Rigidbody rb = currentlyEquippedModel.GetComponent<Rigidbody>();
            if (rb != null) Destroy(rb);

            Interactable interactScript = currentlyEquippedModel.GetComponent<Interactable>();
            if (interactScript != null) Destroy(interactScript);

            // FLASHLIGHT FIX: This forces ANY script on the item with a bool called "equiped" to turn true!
            // It searches for a variable or function without needing to know the script name.
            currentlyEquippedModel.SendMessage("SetEquiped", true, SendMessageOptions.DontRequireReceiver);
        }

        Debug.Log("Equipped: " + item.data.itemName);
    }

    // --- 2.5 UNEQUIPPING ---
    public void UnequipItem()
    {
        // Destroy the physical model in the player's hand
        if (currentlyEquippedModel != null)
        {
            Destroy(currentlyEquippedModel);
        }

        // Wipe the memory of the equipped item
        currentlyEquippedItem = null;

        Debug.Log("Item Unequipped!");
    }


    // --- 3. CONSUMING ---
    public void ConsumeItem(InventoryItemInstance item, InventoryContainer container)
    {
        GameObject tempObj = Instantiate(item.data.objectPrefab, Vector3.zero, Quaternion.identity);
        tempObj.SetActive(false);

        GenericItem consumable = tempObj.GetComponent<GenericItem>();
        if (consumable != null)
        {
            consumable.UseItem();

            item.currentStack--;
            if (item.currentStack <= 0) container.RemoveInstance(item);
        }
        else
        {
            Destroy(tempObj);
        }

        InventoryUI_Builder.Instance.RefreshAllUI();
    }

    // --- 4. QUICK SLOTS ---
    public void UseQuickSlot(int slotNumber)
    {
        InventoryContainer targetSlot = (slotNumber == 1) ? quickSlot1 : quickSlot2;

        foreach (InventoryItemInstance item in targetSlot.grid)
        {
            if (item != null)
            {
                if (item.data.isConsumable) ConsumeItem(item, targetSlot);
                else EquipItem(item);

                return;
            }
        }
    }
}