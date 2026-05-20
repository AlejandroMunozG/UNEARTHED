using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryItem_UI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [HideInInspector] public Transform originalParent;

    // THE UPGRADE: Holds the memory instance
    public InventoryItemInstance itemInstance;

    private CanvasGroup canvasGroup;
    private bool isDragging = false;
    public Transform iconContainer;

    // Track visual rotation during dragging
    public bool isVisuallyRotated = false;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    private void Update()
    {
        if (isDragging && Input.GetKeyDown(KeyCode.R))
        {
            RotateVisuals();
        }
    }

    private void RotateVisuals()
    {
        isVisuallyRotated = !isVisuallyRotated;

        RectTransform rect = GetComponent<RectTransform>();
        Vector2 currentSize = rect.sizeDelta;
        rect.sizeDelta = new Vector2(currentSize.y, currentSize.x);

        if (iconContainer != null) iconContainer.Rotate(0, 0, -90);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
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
        isDragging = false;
        canvasGroup.blocksRaycasts = true;
        transform.SetParent(originalParent);
        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }
}