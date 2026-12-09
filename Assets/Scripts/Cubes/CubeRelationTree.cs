using System;
using System.Collections.Generic;
using UnityEngine;

// Others should only READ from CubeGrid and use RelationTree to modify the CubeGrid
public class CubeRelationTree
{
    private const string _debugPrefix = "[CubeRelationTree]";

    private Dictionary<BaseCube, Relation> _relations = new();

    public void RegisterCube(BaseCube childCube)
    {
        if (_relations.ContainsKey(childCube))
        {
            Debug.LogWarning($"{_debugPrefix} {childCube} already has a relation in the tree!");
            return;
        }

        _relations.Add(childCube, new Relation(childCube));
    }

    public BaseCube FindParent(BaseCube cube)
    {
        if (cube == null)
        {
            Debug.LogWarning($"{_debugPrefix} Cannot find parent of null cube!");
            return null;
        }

        if (!_relations.TryGetValue(cube, out var relation))
        {
            Debug.LogWarning($"{_debugPrefix} No relation of {cube} found!");
            return null;
        }

        return relation.ParentCube;
    }

    public List<BaseCube> FindChildCubes(BaseCube cube)
    {
        if (cube == null)
        {
            Debug.LogWarning($"{_debugPrefix} Cannot find child cubes of null cube!");
            return null;
        }

        if (!_relations.TryGetValue(cube, out var relation))
        {
            Debug.LogWarning($"{_debugPrefix} No relation of {cube} found!");
            return null;
        }

        return relation.ChildCubes;
    }

    public bool AddChildToParent(BaseCube parent, BaseCube child, int row, int col)
    {
        if (child == null)
        {
            Debug.LogWarning($"{_debugPrefix} Cannot add a null child!");
            return false;
        }

        if (!Relation.CheckValidParent(parent))
        {
            Debug.LogWarning($"{_debugPrefix} Trying to assign a child to an invalid parent!");
            return false;
        }

        if (!_relations.TryGetValue(child, out var childRelation))
        {
            Debug.LogWarning($"{_debugPrefix} No relation of child: {child} found!");
            return false;
        }

        if (childRelation.ParentCube == parent)
        {
            Debug.LogWarning($"{_debugPrefix} Trying to re-add child to its same parent");
            return false;
        }

        if (parent == null)
        {
            RemoveFromCurrentParent(child);
            childRelation.ParentCube = parent;
            return true;
        }

        if (!_relations.TryGetValue(parent, out var parentRelation))
        {
            Debug.LogWarning($"{_debugPrefix} No relation of parent: {parent} found!");
            return false;
        }

        // Add to the new parent
        if (parentRelation.AddChild(child, row, col))
        {
            // Remove this child from its current parent if adding to new parent returns success
            RemoveFromCurrentParent(child);
            childRelation.ParentCube = parent;
            return true;
        }
        Debug.LogWarning($"{_debugPrefix} An error occurred, cannot add child: {child} to parent: {parent}!");
        return false;
    }

    public bool RemoveFromCurrentParent(BaseCube child)
    {
        if (!_relations.TryGetValue(child, out var childRelation))
        {
            Debug.Log($"{_debugPrefix} No relation of {child} found!");
            return false;
        }

        if (childRelation.ParentCube == null)
        {
            return false;
        }

        if (_relations.TryGetValue(childRelation.ParentCube, out var parentRelation))
        {
            parentRelation.RemoveChild(child);
        }

        childRelation.ParentCube = null;
        return true;
    }

    // Used for debug only
    public void PrintTree()
    {
        foreach (var relation in _relations)
        {
            Debug.Log($"Cube: {relation.Key}");
            Debug.Log($"Parent: {relation.Value.ParentCube}");
            if (relation.Value.ChildCubes != null)
            {
                Debug.Log("ChildCubes:");
                var childCubes = relation.Value.ChildCubes;
                for (int i = 0; i < relation.Value.ChildCubes.Count; i++)
                {
                    Debug.Log($"Child {i + 1}: {childCubes[i]}");
                }
            }
        }
    }
}

public class Relation
{
    private const string _debugPrefix = "[Relation]";
    private CubeGrid _selfGrid = null;
    private BaseCube _parentCube = null;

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
        return _selfGrid.RemoveChild(child);
    }
}
