using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventoryContainer
{
    public string containerName;
    public int columns;
    public int rows;

    //mathamatical checkerboard for specific box
    public ItemData[,] grid;

    //sets up a blank grid when the game starts
    public void Initialize()
    {
        grid = new ItemData[columns, rows];
    }

    //tries to fit items into this specific box
    public bool TryAddItem(ItemData item)
    {
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                if (CheckFit(x, y, item.width, item.height))
                {
                    PlaceItem(item, x, y);
                    return true;
                }
            }
        }
        return false; // It didn't fit in this box
    }
    
    //checks if the item will be able to be placed in the container
    private bool CheckFit(int startX, int startY, int itemWidth, int itemHeight)
    {
        if (startX + itemWidth > columns || startY + itemHeight > rows) return false;

        for (int y = startY; y < startY + itemHeight; y++)
        {
            for (int x = startX; x < startX + itemWidth; x++)
            {
                if (grid[x, y] != null) return false; // Slot taken
            }
        }
        return true;
    }

    //logic that places the item
    // Call this to remove an item from the grid
    public void RemoveItem(ItemData item)
    {
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                if (grid[x, y] == item)
                {
                    grid[x, y] = null;
                }
            }
        }
    }

    // Call this to place an item
    public void PlaceItem(ItemData item, int startX, int startY)
    {
        for (int y = startY; y < startY + item.height; y++)
        {
            for (int x = startX; x < startX + item.width; x++)
            {
                grid[x, y] = item;
            }
        }
    }

}
