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

        CubesInitResult cubesInitResult = new();

        SceneEventsHub.Instance.InvokeEvent(GameEvent.Cube_StartInit);

        // Init cubes with id
        foreach (var cubeDetails in levelDetails.CubeDetailsList)
        {
            if (!IsValidID(cubeDetails.CubeID))
            {
                Debug.LogWarning($"{_debugPrefix} Invalid cube ID, an ID should neither be a CubeType nor a combination of CubeType with a number!");
                continue;
            }

            if (cubesInitResult.SpawnedCubes.ContainsKey(cubeDetails.CubeID))
            {
                Debug.LogWarning($"{_debugPrefix} Cube with ID: {cubeDetails.Grid} is being init twice!");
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
        Dictionary<CubeType, int> childCubeIDIndex = new();
        foreach (var cubeDetails in levelDetails.CubeDetailsList)
        {
            if (!cubesInitResult.SpawnedCubes.TryGetValue(cubeDetails.CubeID, out _) ||
                cubeDetails.Grid == null ||
                cubeDetails.Grid.Count == 0)
            {
                continue;
            }

            var childCubeIDsGrid = cubeDetails.Grid;

            for (int row = 0; row < childCubeIDsGrid.Count; row++)
            {
                for (int col = 0; col < childCubeIDsGrid[row].Count; col++)
                {
                    for (int i = 0; i < childCubeIDsGrid[row][col].Count; i++)
                    {
                        if (cubesInitResult.SpawnedCubes.ContainsKey(childCubeIDsGrid[row][col][i]))
                        {
                            continue;
                        }

                        if (!Enum.TryParse<CubeType>(childCubeIDsGrid[row][col][i], out var cubeType))
                        {
                            Debug.LogWarning($"{_debugPrefix} Invalid child cube ID: {childCubeIDsGrid[row][col][i]}");
                            continue;
                        }

                        if (!childCubeIDIndex.ContainsKey(cubeType))
                        {
                            childCubeIDIndex.Add(cubeType, 0);
                        }

                        BaseCube childCube = CreateCube(cubeType);

                        if (childCube == null)
                        {
                            Debug.LogWarning($"{_debugPrefix} Cannot init child cube with ID: {childCubeIDsGrid[row][col][i]} of {cubeDetails.CubeID}");
                            continue;
                        }
                        childCubeIDsGrid[row][col][i] = childCubeIDsGrid[row][col][i] + childCubeIDIndex[cubeType].ToString();
                        childCubeIDIndex[cubeType]++;
                        cubesInitResult.SpawnedCubes.Add(childCubeIDsGrid[row][col][i], childCube);
                        cubesInitResult.RelationTree.RegisterCube(childCube); // Add an empty relation for this new cube
                    }
                }
            }
        }

        SceneEventsHub.Instance.InvokeEvent(GameEvent.Cube_StartInitRelations, cubesInitResult);
        SceneEventsHub.Instance.InvokeEvent(GameEvent.Cube_EndInit, cubesInitResult);
    }

    private static bool IsValidID(string ID)
    {
        if (string.IsNullOrEmpty(ID))
        {
            return false;
        }

        if (Enum.TryParse<CubeType>(ID, out _))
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
                newCube = new ContainerCube();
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

public class CubesInitResult
{
    public CubeRelationTree RelationTree = new();
    public Dictionary<string, BaseCube> SpawnedCubes = new();
}
