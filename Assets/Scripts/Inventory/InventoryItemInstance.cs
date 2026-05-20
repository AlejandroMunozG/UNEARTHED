using UnityEngine;

[System.Serializable]
public class InventoryItemInstance
{
    public ItemData data;
    public bool isRotated;

    // Constructor: This is called the moment you pick an item up off the floor
    public InventoryItemInstance(ItemData itemData)
    {
        data = itemData;
        isRotated = false; // Always starts upright
    }

    // Smart getters that automatically calculate the real size based on rotation!
    public int GetWidth()
    {
        return isRotated ? data.height : data.width;
    }

    public int GetHeight()
    {
        return isRotated ? data.width : data.height;
    }
}