using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI; // NEW: We need this to change the image color!

// NEW: Added IPointerEnterHandler and IPointerExitHandler
public class InventorySlot_UI : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    private Image slotImage;
    private Color defaultColor;
    public int x;
    public int y;
    public InventoryContainer container;

    [Header("Hover Settings")]
    public Color hoverColor = new Color(1f, 1f, 1f, 0.3f); // A light, semi-transparent white highlight

    private void Start()
    {
        slotImage = GetComponent<Image>();
        if (slotImage != null)
        {
            defaultColor = slotImage.color; // Remember what color it started as
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Change the color when the mouse touches the square
        if (slotImage != null) slotImage.color = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Change it back when the mouse leaves
        if (slotImage != null) slotImage.color = defaultColor;
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedObject = eventData.pointerDrag;
        if (droppedObject == null) return;

        InventoryItem_UI draggedItem = droppedObject.GetComponent<InventoryItem_UI>();
        if (draggedItem == null || draggedItem.itemData == null) return;

        // 1. Safety: Can we place it here?
        if (transform.childCount > 0) return;

        // 2. Perform the Move in the "Brain"
        InventoryContainer oldContainer = draggedItem.GetComponentInParent<InventorySlot_UI>()?.container;

        // Ensure we don't null reference if it was dragged from a container
        if (oldContainer != null)
        {
            InventoryManager.Instance.UpdateItemPosition(draggedItem.itemData, this.x, this.y, this.container, oldContainer);
        }

        // 3. Update Visuals
        draggedItem.originalParent = transform;
    }
}