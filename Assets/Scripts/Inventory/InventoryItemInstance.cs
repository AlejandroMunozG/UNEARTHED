using UnityEngine;

[System.Serializable]
public class InventoryItemInstance
{
    public ItemData data;
    public bool isRotated;

    // NEW: Track how many of this item are currently in the pile!
    public int currentStack;

    public InventoryItemInstance(ItemData itemData)
    {
        data = itemData;
        isRotated = false;
        currentStack = 1; // It always starts as a stack of 1 when picked up
    }

    public int GetWidth()
    {
        return isRotated ? data.height : data.width;
    }

    public int GetHeight()
    {
        return isRotated ? data.width : data.height;
    }
}