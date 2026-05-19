using System.Collections;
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

    //master list to check all boxes are in order
    private List<InventoryContainer> allContainers = new List<InventoryContainer>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        //inialize individual boxes
        mainBox.Initialize();
        smallBox1.Initialize();
        smallBox2.Initialize();
        smallBox3.Initialize();
        quickSlot1.Initialize();
        quickSlot2.Initialize();

        //adds them to master list
        //items will go to main box then overflow to small boxes !(- - - WON'T OVERFLOW TO QUICK SLOTS - - -)!
        allContainers.Add(mainBox);
        allContainers.Add(smallBox1);
        allContainers.Add(smallBox2);
        allContainers.Add(smallBox3);
    }

    public bool AddItem(ItemData item)
    {
        foreach (InventoryContainer container in allContainers)
        {
            if (container.TryAddItem(item))
            {
                return true;
            }
        }

        Debug.Log("Inventory space full! Cannot pick up " + item.itemName);
        return false;
    }

    public void UpdateItemPosition(ItemData item, int newX, int newY, InventoryContainer newContainer, InventoryContainer oldContainer)
    {
        // 1. Remove from old
        oldContainer.RemoveItem(item);

        // 2. Add to new
        newContainer.PlaceItem(item, newX, newY);

        // 3. Refresh UI
        InventoryUI_Builder.Instance.RefreshAllUI();
    }

}
