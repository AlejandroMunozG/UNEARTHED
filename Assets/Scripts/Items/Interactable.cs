using UnityEngine;

public class Interactable : MonoBehaviour
{
    [Header("Item Data")]
    public ItemData itemData;

    public void PickUp()
    {
        // Wrap the raw data in a new Memory Instance!
        InventoryItemInstance newInstance = new InventoryItemInstance(itemData);

        bool wasPickedUp = InventoryManager.Instance.AddItem(newInstance);

        if (wasPickedUp) Destroy(gameObject);
        else Debug.Log("Backpack is full! Cannot pick up: " + itemData.itemName);
    }
}