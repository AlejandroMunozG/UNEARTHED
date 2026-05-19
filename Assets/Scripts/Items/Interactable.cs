using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    [Header("Item Data")]
    public ItemData itemData;

    public void PickUp()
    {
        // 1. Ask the InventoryManager brain to try and fit the item
        bool wasPickedUp = InventoryManager.Instance.AddItem(itemData);

        // 2. If it fit perfectly, destroy the physical 3D model on the floor!
        if (wasPickedUp)
        {
            Destroy(gameObject);
        }
        else
        {
            // If the bag is full, the item stays on the floor
            Debug.Log("Backpack is full! Cannot pick up: " + itemData.itemName);
        }
    }
}