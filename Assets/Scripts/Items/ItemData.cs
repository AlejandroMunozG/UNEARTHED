using UnityEngine;

[CreateAssetMenu(fileName = "New Item Data", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    [Header("Item Info")]
    public string itemName;
    public Sprite itemIcon;

    [TextArea(3, 5)]
    public string description;

    [Header("In-Game Object")]
    public GameObject objectPrefab;

    [Header("Action Settings")]
    public bool isConsumable = false;

    [Header("Inventory Settings & Grid Dimensions")]
    public bool isStackable = false;
    public int maxStack = 1;
    public int width = 1;
    public int height = 1;
}