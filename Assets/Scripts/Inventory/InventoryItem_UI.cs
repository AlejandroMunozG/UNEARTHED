using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryItem_UI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [HideInInspector] public Transform originalParent;
    public ItemData itemData;
    private CanvasGroup canvasGroup;
    private bool isDragging = false; // Track if we are holding it
    public Transform iconContainer;

    // Track the current rotation
    private bool isRotated = false;

    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    private void Update()
    {
        // Only allow rotation if we are currently dragging the item
        if (isDragging && Input.GetKeyDown(KeyCode.R))
        {
            RotateItem();
        }
    }

    private void RotateItem()
    {
        // 1. Swap dimensions on the Logic Box (The Parent)
        RectTransform rect = GetComponent<RectTransform>();
        Vector2 currentSize = rect.sizeDelta;

        // Swap width and height
        rect.sizeDelta = new Vector2(currentSize.y, currentSize.x);

        // 2. Rotate ONLY the visual child (The IconContainer)
        if (iconContainer != null)
        {
            // Add 90 degrees to whatever the current rotation is
            iconContainer.Rotate(0, 0, -90);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true; // Start listening for 'R'
        originalParent = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false; // Stop listening for 'R'
        canvasGroup.blocksRaycasts = true;
        transform.SetParent(originalParent);
        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }
}