using System;
using System.Collections.Generic;
using UnityEngine;

public class CubesManager
{
    private const string _debugPrefix = "[CubesManager]";

    private static CubesManager _instance = null;
    private CubeRelationTree _relationTree = null;
    private Dictionary<string, BaseCube> _cubesIDs = new(); // Only used when init for cubes with ID and by RecursiveCamera

    public static CubesManager Instance
    {
        get => _instance;
    }

    public CubeRelationTree RelationTree
    {
        get => _relationTree;
    }

    public static void New()
    {
        _instance = new();
    }

    public static void Clear()
    {
        _instance = null;
    }

    public void Init(LevelDetails levelDetails)
    {
        if (levelDetails == null)
        {
            Debug.LogWarning($"{_debugPrefix} Cannot init with a null LevelDetails!");
            return;
        }

        ClearData();

        _relationTree = new CubeRelationTree();

        SceneEventsHub.Instance.InvokeEvent(GameEvent.CubesInitStarts);

        // Init cubes with ids
        foreach (var cubeDetails in levelDetails.CubeDetailsList)
        {
            if (Enum.TryParse<CubeType>(cubeDetails.CubeID, out var cubeType))
            {
                Debug.LogWarning($"{_debugPrefix} Cube ID: {cubeDetails.CubeID} should not be a CubeType!");
                continue;
            }

            if (_cubesIDs.ContainsKey(cubeDetails.CubeID))
            {
                Debug.LogWarning($"{_debugPrefix} Cube with ID: {cubeDetails.CubeGrid} is being init twice!");
                continue;
            }

            BaseCube newCube = CreateCube(cubeDetails.CubeType);

            if (newCube == null)
            {
                Debug.LogWarning($"{_debugPrefix} Cannot init cube with ID: {cubeDetails.CubeID}");
                continue;
            }

            newCube.Init(cubeDetails);
            _cubesIDs.Add(cubeDetails.CubeID, newCube);
            _relationTree.RegisterCube(newCube); // Add an empty relation for this new cube
        }

        // Init relation between cubes, check for cubes containing other cubes
        foreach (var cubeDetails in levelDetails.CubeDetailsList)
        {
            if (!_cubesIDs.TryGetValue(cubeDetails.CubeID, out var parentCube) || cubeDetails.CubeGrid == null || cubeDetails.CubeGrid.Count == 0)
            {
                continue;
            }

            for (int row = 0; row < cubeDetails.CubeGrid.Count; row++)
            {
                for (int col = 0; col < cubeDetails.CubeGrid[row].Count; col++)
                {
                    BaseCube childCube = null;
                    if (Enum.TryParse<CubeType>(cubeDetails.CubeGrid[row][col], out var cubeType))
                    {
                        childCube = CreateCube(cubeType);
                    }
                    else
                    {
                        _cubesIDs.TryGetValue(cubeDetails.CubeGrid[row][col], out childCube);
                    }

                    if (childCube == null)
                    {
                        continue;
                    }

                    _relationTree.AddChildToParent(parentCube, childCube, row, col);
                }
            }
        }

        SceneEventsHub.Instance.InvokeEvent(GameEvent.CubesInitEnds);
    }

    public BaseCube FindCube(string ID)
    {
        if (!_cubesIDs.TryGetValue(ID, out var result))
        {
            return null;
        }

        return result;
    }

    public BaseCube FindCube(Func<BaseCube, bool> condition)
    {
        foreach (var cubeID in _cubesIDs)
        {
            if (condition.Invoke(cubeID.Value))
            {
                return cubeID.Value;
            }
        }

        return null;
    }

    public List<BaseCube> FindCubes(Func<BaseCube, bool> condition)
    {
        List<BaseCube> result = new();
        foreach (var cubeID in _cubesIDs)
        {
            if (condition.Invoke(cubeID.Value))
            {
                result.Add(cubeID.Value);
            }
        }

        return result;
    }

    public void ClearData()
    {
        _relationTree = null;
        _cubesIDs = new();
    }

    // Used for debug only
    public void PrintAllCubes()
    {
        Debug.Log("Cubes with ID: ");
        foreach (var cube in _cubesIDs)
        {
            Debug.Log($"CubeID: {cube.Key}, Cube: {cube.Value}");
        }
    }

    // Used for debug only
    public void PrintRelations()
    {
        _relationTree?.PrintTree();
    }

    private BaseCube CreateCube(CubeType cubeType)
    {
        BaseCube newCube = null;
        switch (cubeType)
        {
            case CubeType.Solid:
                newCube = new SolidCube();
                break;
            case CubeType.Container:
                break;
            case CubeType.Clone:
                break;
            case CubeType.PlayerButton:
                newCube = new PlayerButton();
                break;
            case CubeType.NormalButton:
                break;
        }

        return newCube;
    }

}
