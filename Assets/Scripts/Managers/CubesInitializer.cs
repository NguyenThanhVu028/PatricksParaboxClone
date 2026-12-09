using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CubesInitializer
{
    private const string _debugPrefix = "[CubesInitializer]";

    public static void InitCubesAndRelations(LevelDetails levelDetails)
    {
        if (levelDetails == null)
        {
            Debug.LogWarning($"{_debugPrefix} Cannot init with a null LevelDetails!");
            return;
        }

        CubesInitResult cubesInitResult = new()
        {
            RelationTree = new(),
            SpawnedCubes = new()
        };

        SceneEventsHub.Instance.InvokeEvent(GameEvent.Cube_InitStart);

        // Init cubes with id
        foreach (var cubeDetails in levelDetails.CubeDetailsList)
        {
            if (Enum.TryParse<CubeType>(cubeDetails.CubeID, out _) || !IsValidID(cubeDetails.CubeID))
            {
                Debug.LogWarning($"{_debugPrefix} Invalid cube ID, an ID should neither be a CubeType nor a combination of CubeType with a number!");
                continue;
            }

            if (cubesInitResult.SpawnedCubes.ContainsKey(cubeDetails.CubeID))
            {
                Debug.LogWarning($"{_debugPrefix} Cube with ID: {cubeDetails.ChildCubeIdsGrid} is being init twice!");
                continue;
            }

            BaseCube newCube = CreateCube(cubeDetails.CubeType);

            if (newCube == null)
            {
                Debug.LogWarning($"{_debugPrefix} Cannot init cube with ID: {cubeDetails.CubeID}");
                continue;
            }

            newCube.Init(cubeDetails);
            cubesInitResult.SpawnedCubes.Add(cubeDetails.CubeID, newCube);
            cubesInitResult.RelationTree.RegisterCube(newCube); // Add an empty relation for this new cube
        }

        // Init sub-cubes
        foreach (var cubeDetails in levelDetails.CubeDetailsList)
        {
            if (!cubesInitResult.SpawnedCubes.TryGetValue(cubeDetails.CubeID, out _) ||
                cubeDetails.ChildCubeIdsGrid == null ||
                cubeDetails.ChildCubeIdsGrid.Count == 0)
            {
                continue;
            }

            var childCubeIdsGrid = cubeDetails.ChildCubeIdsGrid;
            Dictionary<CubeType, int> childCubeIDIndex = new();

            for (int row = 0; row < childCubeIdsGrid.Count; row++)
            {
                for (int col = 0; col < childCubeIdsGrid[row].Count; col++)
                {
                    for (int i = 0; i < childCubeIdsGrid[row][col].Count; i++)
                    {
                        if (cubesInitResult.SpawnedCubes.ContainsKey(childCubeIdsGrid[row][col][i]))
                        {
                            continue;
                        }

                        if (!Enum.TryParse<CubeType>(childCubeIdsGrid[row][col][i], out var cubeType))
                        {
                            Debug.LogWarning($"{_debugPrefix} Invalid child cube ID: {childCubeIdsGrid[row][col][i]}");
                            continue;
                        }

                        if (!childCubeIDIndex.ContainsKey(cubeType))
                        {
                            childCubeIDIndex.Add(cubeType, 0);
                        }

                        BaseCube childCube = CreateCube(cubeType);

                        if (childCube == null)
                        {
                            Debug.LogWarning($"{_debugPrefix} Cannot init child cube with ID: {childCubeIdsGrid[row][col][i]} of {cubeDetails.CubeID}");
                            continue;
                        }
                        childCubeIdsGrid[row][col][i] = childCubeIdsGrid[row][col][i] + childCubeIDIndex[cubeType].ToString();
                        childCubeIDIndex[cubeType]++;
                        cubesInitResult.SpawnedCubes.Add(childCubeIdsGrid[row][col][i], childCube);
                        cubesInitResult.RelationTree.RegisterCube(childCube); // Add an empty relation for this new cube
                    }
                }
            }
        }

        SceneEventsHub.Instance.InvokeEvent(GameEvent.Cube_InitEnd, cubesInitResult);
    }

    private static bool IsValidID(string ID)
    {
        if (string.IsNullOrEmpty(ID))
        {
            return false;
        }

        string prefix;
        string suffix;
        int separationIndex;

        for (separationIndex = 0; separationIndex < ID.Length; separationIndex++)
        {
            if (!char.IsLetter(ID[separationIndex]))
            {
                break;
            }
        }

        prefix = ID[..separationIndex];
        suffix = ID[separationIndex..];

        if (Enum.TryParse(typeof(CubeType), prefix, out _) && int.TryParse(suffix, out _))
        {
            return false;
        }

        return true;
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
        public Dictionary<string, BaseCube> SpawnedCubes;
    }

}
