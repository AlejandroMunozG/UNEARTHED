using UnityEngine;
using TMPro;

public class InventoryContextMenu : MonoBehaviour
{
    public static InventoryContextMenu Instance;

    public GameObject menuPanel;
    public TextMeshProUGUI actionButtonText;

    private InventoryItemInstance selectedItem;
    private InventoryContainer selectedContainer;

    private void Awake()
    {
        Instance = this;
        menuPanel.SetActive(false);
    }

    public void OpenMenu(InventoryItemInstance item, InventoryContainer container, Vector2 mousePosition)
    {
        selectedItem = item;
        selectedContainer = container;

        // SMART TEXT LOGIC
        if (item.data.isConsumable)
        {
            actionButtonText.text = "Use";
        }
        else
        {
            // Is the item we clicked on the EXACT same item we are currently holding?
            if (item == InventoryManager.Instance.currentlyEquippedItem)
            {
                actionButtonText.text = "Unequip";
            }
            else
            {
                actionButtonText.text = "Equip";
            }
        }

        menuPanel.transform.position = mousePosition;
        menuPanel.SetActive(true);
    }

    public void Button_Action()
    {
        if (selectedItem.data.isConsumable)
        {
            InventoryManager.Instance.ConsumeItem(selectedItem, selectedContainer);
        }
        else
        {
            // NEW: Check if the button is acting as an Unequip or Equip button!
            if (selectedItem == InventoryManager.Instance.currentlyEquippedItem)
            {
                InventoryManager.Instance.UnequipItem();
            }
            else
            {
                InventoryManager.Instance.EquipItem(selectedItem);
            }
        }

        menuPanel.SetActive(false);
    }

    public void Button_Drop()
    {
        InventoryManager.Instance.DropItem(selectedItem, selectedContainer);
        menuPanel.SetActive(false);
    }

    public void CloseMenu()
    {
        menuPanel.SetActive(false);
    }
}