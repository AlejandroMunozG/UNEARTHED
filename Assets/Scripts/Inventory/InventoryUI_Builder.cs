using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI_Builder : MonoBehaviour
{
    public static InventoryUI_Builder Instance { get; private set; }

    [Header("Slot Prefabs")]
    public GameObject mainSlotPrefab;
    public GameObject smallSlotPrefab;
    public GameObject quickSlotPrefab;

    [Header("Item Picture Prefab")]
    public GameObject itemIconPrefab;

    [Header("UI Panels")]
    public Transform mainBoxUIPanel;
    public Transform smallBox1UIPanel;
    public Transform smallBox2UIPanel;
    public Transform smallBox3UIPanel;
    public Transform quickSlot1UIPanel;
    public Transform quickSlot2UIPanel;

    private GameObject[,] mainBoxUISlots;
    private GameObject[,] smallBox1UISlots;
    private GameObject[,] smallBox2UISlots;
    private GameObject[,] smallBox3UISlots;
    private GameObject[,] quickSlot1UISlots;
    private GameObject[,] quickSlot2UISlots;

    private bool hasBuiltGrids = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void BuildAllBackgroundGrids()
    {
        mainBoxUISlots = SetupGridUI(InventoryManager.Instance.mainBox, mainBoxUIPanel, mainSlotPrefab);
        smallBox1UISlots = SetupGridUI(InventoryManager.Instance.smallBox1, smallBox1UIPanel, smallSlotPrefab);
        smallBox2UISlots = SetupGridUI(InventoryManager.Instance.smallBox2, smallBox2UIPanel, smallSlotPrefab);
        smallBox3UISlots = SetupGridUI(InventoryManager.Instance.smallBox3, smallBox3UIPanel, smallSlotPrefab);
        quickSlot1UISlots = SetupGridUI(InventoryManager.Instance.quickSlot1, quickSlot1UIPanel, quickSlotPrefab);
        quickSlot2UISlots = SetupGridUI(InventoryManager.Instance.quickSlot2, quickSlot2UIPanel, quickSlotPrefab);
    }

    private GameObject[,] SetupGridUI(InventoryContainer containerData, Transform uiPanel, GameObject slotPrefab)
    {
        GridLayoutGroup gridLayout = uiPanel.GetComponent<GridLayoutGroup>();
        if (gridLayout != null)
        {
            gridLayout.constraintCount = containerData.columns;
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        }

        GameObject[,] generatedSlots = new GameObject[containerData.columns, containerData.rows];
        for (int y = 0; y < containerData.rows; y++)
        {
            for (int x = 0; x < containerData.columns; x++)
            {
                GameObject newSlot = Instantiate(slotPrefab, uiPanel);
                generatedSlots[x, y] = newSlot;

                // THE CRITICAL FIX: Tell EVERY slot its identity right when it's born!
                InventorySlot_UI slotScript = newSlot.GetComponent<InventorySlot_UI>();
                if (slotScript != null)
                {
                    slotScript.x = x;
                    slotScript.y = y;
                    slotScript.container = containerData;
                }
            }
        }
        return generatedSlots;
    }

    public void RefreshAllUI()
    {
        if (!hasBuiltGrids)
        {
            BuildAllBackgroundGrids();
            hasBuiltGrids = true;
        }

        DrawItems(InventoryManager.Instance.mainBox, mainBoxUISlots, mainBoxUIPanel.GetComponent<GridLayoutGroup>());
        DrawItems(InventoryManager.Instance.smallBox1, smallBox1UISlots, smallBox1UIPanel.GetComponent<GridLayoutGroup>());
        DrawItems(InventoryManager.Instance.smallBox2, smallBox2UISlots, smallBox2UIPanel.GetComponent<GridLayoutGroup>());
        DrawItems(InventoryManager.Instance.smallBox3, smallBox3UISlots, smallBox3UIPanel.GetComponent<GridLayoutGroup>());
        DrawItems(InventoryManager.Instance.quickSlot1, quickSlot1UISlots, quickSlot1UIPanel.GetComponent<GridLayoutGroup>());
        DrawItems(InventoryManager.Instance.quickSlot2, quickSlot2UISlots, quickSlot2UIPanel.GetComponent<GridLayoutGroup>());
    }

    public InventorySlot_UI GetSlotUI(InventoryContainer container, int x, int y)
    {
        // Safety check to make sure we don't look outside the grid
        if (container == null || x < 0 || y < 0 || x >= container.columns || y >= container.rows) return null;

        if (container == InventoryManager.Instance.mainBox) return mainBoxUISlots[x, y].GetComponent<InventorySlot_UI>();
        if (container == InventoryManager.Instance.smallBox1) return smallBox1UISlots[x, y].GetComponent<InventorySlot_UI>();
        if (container == InventoryManager.Instance.smallBox2) return smallBox2UISlots[x, y].GetComponent<InventorySlot_UI>();
        if (container == InventoryManager.Instance.smallBox3) return smallBox3UISlots[x, y].GetComponent<InventorySlot_UI>();
        if (container == InventoryManager.Instance.quickSlot1) return quickSlot1UISlots[x, y].GetComponent<InventorySlot_UI>();
        if (container == InventoryManager.Instance.quickSlot2) return quickSlot2UISlots[x, y].GetComponent<InventorySlot_UI>();

        return null;
    }

    private void DrawItems(InventoryContainer container, GameObject[,] uiSlots, GridLayoutGroup layout)
    {
        foreach (Transform slot in layout.transform)
        {
            foreach (Transform child in slot) Destroy(child.gameObject);
        }

        List<InventoryItemInstance> drawnItems = new List<InventoryItemInstance>();

        for (int y = 0; y < container.rows; y++)
        {
            for (int x = 0; x < container.columns; x++)
            {
                InventoryItemInstance item = container.grid[x, y];

                if (item != null && !drawnItems.Contains(item))
                {
                    drawnItems.Add(item);

                    GameObject iconObj = Instantiate(itemIconPrefab, uiSlots[x, y].transform);
                    InventoryItem_UI itemUI = iconObj.GetComponent<InventoryItem_UI>();

                    if (itemUI != null)
                    {
                        itemUI.itemInstance = item;
                        itemUI.isVisuallyRotated = item.isRotated;

                        itemUI.UpdateStackDisplay();

                        if (item.isRotated && itemUI.iconContainer != null)
                        {
                            itemUI.iconContainer.localRotation = Quaternion.Euler(0, 0, -90);
                        }

                        // THE FIX: We use itemUI to access the iconContainer safely!
                        if (itemUI.iconContainer != null)
                        {
                            itemUI.iconContainer.GetComponent<Image>().sprite = item.data.itemIcon;
                        }
                    }

                    // --- NEW FIX: Set the outer box AND the inner art explicitly ---
                    RectTransform parentRect = iconObj.GetComponent<RectTransform>();

                    float boxWidth = (item.GetWidth() * layout.cellSize.x) + ((item.GetWidth() - 1) * layout.spacing.x);
                    float boxHeight = (item.GetHeight() * layout.cellSize.y) + ((item.GetHeight() - 1) * layout.spacing.y);

                    parentRect.sizeDelta = new Vector2(boxWidth, boxHeight);
                    parentRect.anchoredPosition = Vector2.zero;

                    if (itemUI != null && itemUI.iconContainer != null)
                    {
                        RectTransform iconRect = itemUI.iconContainer.GetComponent<RectTransform>();

                        // Lock the inner art to its true shape so it never stretches!
                        if (item.isRotated)
                        {
                            iconRect.sizeDelta = new Vector2(boxHeight, boxWidth);
                        }
                        else
                        {
                            iconRect.sizeDelta = new Vector2(boxWidth, boxHeight);
                        }
                    }
                }
            }
        }
    }
}