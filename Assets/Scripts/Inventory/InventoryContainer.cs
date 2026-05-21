using UnityEngine;

[System.Serializable]
public class InventoryContainer
{
    public string containerName;
    public int columns;
    public int rows;

    public InventoryItemInstance[,] grid;

    public void Initialize()
    {
        grid = new InventoryItemInstance[columns, rows];
    }

    public bool TryAddItem(InventoryItemInstance item)
    {
        // 1. STACKING CHECK: Try to find an existing stack first
        if (item.data.isStackable)
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    InventoryItemInstance gridItem = grid[x, y];

                    if (gridItem != null && gridItem.data == item.data)
                    {
                        if (gridItem.currentStack < gridItem.data.maxStack)
                        {
                            gridItem.currentStack++;
                            return true;
                        }
                    }
                }
            }
        }

        // 2. EMPTY SPOT CHECK: Find a new spot
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                if (CheckFit(x, y, item.GetWidth(), item.GetHeight()))
                {
                    PlaceItem(item, x, y, item.GetWidth(), item.GetHeight());
                    return true;
                }
            }
        }

        return false;
    }

    public bool CheckFit(int startX, int startY, int itemWidth, int itemHeight)
    {
        if (startX + itemWidth > columns || startY + itemHeight > rows) return false;

        for (int y = startY; y < startY + itemHeight; y++)
        {
            for (int x = startX; x < startX + itemWidth; x++)
            {
                if (grid[x, y] != null) return false;
            }
        }
        return true;
    }

    public void PlaceItem(InventoryItemInstance item, int startX, int startY, int itemWidth, int itemHeight)
    {
        for (int y = startY; y < startY + itemHeight; y++)
        {
            for (int x = startX; x < startX + itemWidth; x++)
            {
                grid[x, y] = item;
            }
        }
    }

    public void EraseItem(InventoryItemInstance item, int startX, int startY, int itemWidth, int itemHeight)
    {
        for (int y = startY; y < startY + itemHeight; y++)
        {
            for (int x = startX; x < startX + itemWidth; x++)
            {
                if (grid[x, y] == item)
                {
                    grid[x, y] = null;
                }
            }
        }
    }

    public void RemoveInstance(InventoryItemInstance itemToRemove)
    {
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                if (grid[x, y] == itemToRemove)
                {
                    grid[x, y] = null;
                }
            }
        }
    }
}