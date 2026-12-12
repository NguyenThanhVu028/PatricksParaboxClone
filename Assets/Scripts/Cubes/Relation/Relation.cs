using System.Collections.Generic;
using UnityEngine;

public class Relation
{
    private const string _debugPrefix = "[Relation]";
    private CubeGrid _selfGrid = null;
    private BaseCube _parentCube = null;
    private List<BaseCube> _removedChildren = new();

    public BaseCube ParentCube
    {
        get => _parentCube;
        set
        {
            if (!CheckValidParent(value))
            {
                Debug.LogWarning($"{_debugPrefix} Trying to assign invalid parent!");
                return;
            }
            _parentCube = value;
        }
    }

    public List<BaseCube> ChildCubes
    {
        get
        {
            if (_selfGrid == null)
            {
                return null;
            }

            return _selfGrid.GetAllChildren();
        }
    }

    public Relation(BaseCube selfCube, BaseCube parentCube = null)
    {
        ParentCube = parentCube;
        _selfGrid = selfCube.GetComponent<CubeGrid>();
    }

    public static bool CheckValidParent(BaseCube parent)
    {
        return parent == null || parent.TryGetComponent(out CubeGrid cubeGrid);
    }

    public bool AddChild(BaseCube child, int row, int col)
    {
        if (_selfGrid == null)
        {
            Debug.LogWarning($"{_debugPrefix} Cube must contain CubeGrid component to have children!");
            return false;
        }
        return _selfGrid.AddChild(child, row, col);
    }

    public bool RemoveChild(BaseCube child)
    {
        if (_selfGrid == null)
        {
            Debug.LogWarning($"{_debugPrefix} Cube must contain CubeGrid component to have children!");
            return false;
        }
        if (_selfGrid.RemoveChild(child))
        {
            _removedChildren.Add(child);
            return true;
        }
        return false;
    }

    public void ClearRemovedChildrenList()
    {
        _removedChildren.Clear();
    }
}
