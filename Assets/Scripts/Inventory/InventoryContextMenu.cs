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

        actionButtonText.text = item.data.isConsumable ? "Use" : "Equip";

        menuPanel.transform.position = mousePosition;
        menuPanel.SetActive(true);
    }

    public void Button_Action()
    {
        if (selectedItem.data.isConsumable)
            InventoryManager.Instance.ConsumeItem(selectedItem, selectedContainer);
        else
            InventoryManager.Instance.EquipItem(selectedItem);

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