using System;
using System.Collections.Generic;
using UnityEngine;

public class CubeGrid : MyComponent
{
    // One slot can contain multiple children
    private List<BaseCube>[,] _grid = null;

    public CubeGrid(int rowCount, int columnCount)
    {
        _grid = new List<BaseCube>[rowCount, columnCount];
    }

    public bool AddChild(BaseCube child, int row, int col)
    {
        if (row < 0 || row >= _grid.GetLength(0) || col < 0 || col >= _grid.GetLength(1))
        {
            Debug.LogWarning($"{DebugPrefix} Trying to add child at invalid position: {row}, {col} while grid size is {_grid.GetLength(0)} {_grid.GetLength(1)}");
            return false;
        }

        if (_grid[row, col] == null)
        {
            _grid[row, col] = new();
        }

        _grid[row, col].Add(child);
        return true;
    }
    public bool RemoveChild(BaseCube cubeToRemove)
    {
        foreach (var slot in _grid)
        {
            if (slot == null)
            {
                continue;
            }
            if (slot.Contains(cubeToRemove))
            {
                slot.Remove(cubeToRemove);
                return true;
            }
        }
        return false;
    }

    public List<BaseCube> GetAllChildren(Func<BaseCube, bool> condition = null)
    {
        List<BaseCube> result = new();
        foreach (var slot in _grid)
        {
            if (slot == null)
            {
                continue;
            }

            foreach (var child in slot)
            {
                if (condition.Invoke(child))
                {
                    result.Add(child);
                }
            }
        }
        return result;
    }
}
