using System;
using System.Collections.Generic;
using UnityEngine;

public class CubesInitializer
{
    private const string _debugPrefix = "[CubesManager]";

    public static void InitCubesAndRelations(LevelDetails levelDetails)
    {
        CubesInitResult cubesInitResult = new()
        {
            RelationTree = new(),
            AllCubes = new()
        };

        if (levelDetails == null)
        {
            Debug.LogWarning($"{_debugPrefix} Cannot init with a null LevelDetails!");
            return;
        }

        Dictionary<string, BaseCube> _cubesIDs = new();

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
            cubesInitResult.AllCubes.Add(newCube);
            cubesInitResult.RelationTree.RegisterCube(newCube); // Add an empty relation for this new cube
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
                        if (childCube != null)
                        {
                            cubesInitResult.AllCubes.Add(childCube);
                        }
                    }
                    else
                    {
                        _cubesIDs.TryGetValue(cubeDetails.CubeGrid[row][col], out childCube);
                    }

                    if (childCube == null)
                    {
                        continue;
                    }

                    cubesInitResult.RelationTree.AddChildToParent(parentCube, childCube, row, col);
                }
            }
        }

        SceneEventsHub.Instance.InvokeEvent(GameEvent.CubesInitEnds, cubesInitResult);
    }

    private static BaseCube CreateCube(CubeType cubeType)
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

    public struct CubesInitResult
    {
        public CubeRelationTree RelationTree;
        public List<BaseCube> AllCubes;
    }

}
