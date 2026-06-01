using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlot_UI : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    private Image slotImage;
    private Color defaultColor;
    public int x;
    public int y;
    public InventoryContainer container;

    [Header("Hover Settings")]
    public Color hoverColor = new Color(1f, 1f, 1f, 0.3f);

    public GameObject highlightOutline; // Drag your outline object here in the Inspector

    private void Start()
    {
        slotImage = GetComponent<Image>();
        if (slotImage != null) defaultColor = slotImage.color;
    }

    public void ColorSlot(bool highlight)
    {
        if (slotImage != null) slotImage.color = highlight ? hoverColor : defaultColor;
    }

    private void HighlightArea(int width, int height, bool highlight)
    {
        // Loop through the adjacent squares based on the item's width and height
        for (int currentY = y; currentY < y + height; currentY++)
        {
            for (int currentX = x; currentX < x + width; currentX++)
            {
                InventorySlot_UI slot = InventoryUI_Builder.Instance.GetSlotUI(container, currentX, currentY);
                if (slot != null) slot.ColorSlot(highlight);
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            InventoryItem_UI draggedItem = eventData.pointerDrag.GetComponent<InventoryItem_UI>();
            if (draggedItem != null && draggedItem.itemInstance != null)
            {
                // Find out how big the footprint should be based on rotation
                int w = draggedItem.isVisuallyRotated ? draggedItem.itemInstance.data.height : draggedItem.itemInstance.data.width;
                int h = draggedItem.isVisuallyRotated ? draggedItem.itemInstance.data.width : draggedItem.itemInstance.data.height;

                HighlightArea(w, h, true);
                return;
            }
        }
        // If not dragging anything, just highlight this one slot
        ColorSlot(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            InventoryItem_UI draggedItem = eventData.pointerDrag.GetComponent<InventoryItem_UI>();
            if (draggedItem != null && draggedItem.itemInstance != null)
            {
                int w = draggedItem.isVisuallyRotated ? draggedItem.itemInstance.data.height : draggedItem.itemInstance.data.width;
                int h = draggedItem.isVisuallyRotated ? draggedItem.itemInstance.data.width : draggedItem.itemInstance.data.height;

                HighlightArea(w, h, false);
                return;
            }
        }
        ColorSlot(false);
    }

    public void OnDrop(PointerEventData eventData)
    {
        GameObject droppedObject = eventData.pointerDrag;
        if (droppedObject == null) return;

        InventoryItem_UI draggedItem = droppedObject.GetComponent<InventoryItem_UI>();
        if (draggedItem == null || draggedItem.itemInstance == null) return;

        int w = draggedItem.isVisuallyRotated ? draggedItem.itemInstance.data.height : draggedItem.itemInstance.data.width;
        int h = draggedItem.isVisuallyRotated ? draggedItem.itemInstance.data.width : draggedItem.itemInstance.data.height;

        // Turn off the highlight right as we drop it so it doesn't get stuck!
        HighlightArea(w, h, false);

        InventorySlot_UI oldSlot = draggedItem.originalParent.GetComponent<InventorySlot_UI>();

        if (oldSlot != null && oldSlot.container != null)
        {
            oldSlot.container.EraseItem(draggedItem.itemInstance, oldSlot.x, oldSlot.y, draggedItem.itemInstance.GetWidth(), draggedItem.itemInstance.GetHeight());
        }

        if (!this.container.CheckFit(this.x, this.y, w, h))
        {
            if (oldSlot != null && oldSlot.container != null)
            {
                oldSlot.container.PlaceItem(draggedItem.itemInstance, oldSlot.x, oldSlot.y, draggedItem.itemInstance.GetWidth(), draggedItem.itemInstance.GetHeight());
            }
            return;
        }

        draggedItem.itemInstance.isRotated = draggedItem.isVisuallyRotated;
        this.container.PlaceItem(draggedItem.itemInstance, this.x, this.y, w, h);
        draggedItem.originalParent = transform;
    }

    public void Unhighlight()
    {
        ColorSlot(false); // FIX: Make sure the tint gets reset too!
        if (highlightOutline != null)
        {
            highlightOutline.SetActive(false); // Turns the yellow outline off
        }
    }
}