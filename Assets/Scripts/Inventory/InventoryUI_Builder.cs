using System.Collections;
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

    [Header("UI Panels (With Grid Layout Groups)")]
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

    // THE FIX: A lock to ensure we only build the grids once!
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
            }
        }
        return generatedSlots;
    }

    public void RefreshAllUI()
    {
        // THE FIX: Build the grids the exact millisecond the backpack opens for the first time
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

    private void DrawItems(InventoryContainer container, GameObject[,] uiSlots, GridLayoutGroup layout)
    {
        foreach (Transform slot in layout.transform)
        {
            foreach (Transform child in slot)
            {
                Destroy(child.gameObject);
            }
        }

        List<ItemData> drawnItems = new List<ItemData>();

        for (int y = 0; y < container.rows; y++)
        {
            for (int x = 0; x < container.columns; x++)
            {
                ItemData item = container.grid[x, y];

                if (item != null && !drawnItems.Contains(item))
                {
                    drawnItems.Add(item);

                    GameObject iconObj = Instantiate(itemIconPrefab, uiSlots[x, y].transform);

                    InventoryItem_UI itemUI = iconObj.GetComponent<InventoryItem_UI>();
                    if (itemUI != null)
                    {
                        itemUI.itemData = item;
                        // CRITICAL: Tell the slot who it is so it can report back to the manager
                        InventorySlot_UI slotUI = uiSlots[x, y].GetComponent<InventorySlot_UI>();
                        if (slotUI != null)
                        {
                            slotUI.x = x;
                            slotUI.y = y;
                            slotUI.container = container;
                        }
                    }

                    iconObj.GetComponent<Image>().sprite = item.itemIcon;

                    RectTransform rect = iconObj.GetComponent<RectTransform>();

                    float width = (item.width * layout.cellSize.x) + ((item.width - 1) * layout.spacing.x);
                    float height = (item.height * layout.cellSize.y) + ((item.height - 1) * layout.spacing.y);

                    rect.sizeDelta = new Vector2(width, height);
                    rect.anchoredPosition = Vector2.zero;
                }
            }
        }
    }
}