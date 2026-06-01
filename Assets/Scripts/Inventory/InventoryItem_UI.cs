using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryItem_UI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    [HideInInspector] public Transform originalParent;
    public InventoryItemInstance itemInstance;

    private CanvasGroup canvasGroup;
    private bool isDragging = false;
    public Transform iconContainer;

    public bool isVisuallyRotated = false;

    [Header("UI References")]
    public TextMeshProUGUI stackText;

    [Header("Custom Controls")]
    public PointerEventData.InputButton actionButton = PointerEventData.InputButton.Right;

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

    public void UpdateStackDisplay()
    {
        if (stackText != null)
        {
            if (itemInstance.data.isStackable && itemInstance.currentStack > 1)
            {
                stackText.gameObject.SetActive(true);
                stackText.text = itemInstance.currentStack.ToString();
            }
            else
            {
                stackText.gameObject.SetActive(false);
            }
        }
    }

    private void RotateVisuals()
    {
        isVisuallyRotated = !isVisuallyRotated;

        RectTransform rect = GetComponent<RectTransform>();
        Vector2 currentSize = rect.sizeDelta;
        rect.sizeDelta = new Vector2(currentSize.y, currentSize.x);

        if (iconContainer != null)
        {
            float exactRotation = isVisuallyRotated ? -90f : 0f;
            iconContainer.localRotation = Quaternion.Euler(0, 0, exactRotation);
        }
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

        // THE REAL FIX: 
        // If the drop succeeded, OnDrop made these variables match.
        // If the drop failed/canceled, they won't match, so it reverts the visuals!
        if (isVisuallyRotated != itemInstance.isRotated)
        {
            RotateVisuals();
        }

        // Forcefully turn off every single slot highlight on the board
        InventorySlot_UI[] allSlots = FindObjectsOfType<InventorySlot_UI>();
        foreach (InventorySlot_UI slot in allSlots)
        {
            slot.Unhighlight();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == actionButton)
        {
            InventorySlot_UI parentSlot = GetComponentInParent<InventorySlot_UI>();

            if (parentSlot != null && InventoryContextMenu.Instance != null)
            {
                InventoryContextMenu.Instance.OpenMenu(itemInstance, parentSlot.container, Input.mousePosition);
            }
        }
    }
}