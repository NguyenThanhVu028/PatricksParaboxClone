using System;
using System.Collections.Generic;
using UnityEngine;

public class CubeGrid : MyComponent
{
    public void AddChild(BaseCube child, int row, int col)
    {

    }
    public void RemoveChild(BaseCube cubeToRemove)
    {

    }

    public List<BaseCube> GetChildren(Func<BaseCube, bool> condition = null)
    {
        return new();
    }
}
