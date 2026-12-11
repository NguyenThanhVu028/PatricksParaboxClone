using System;
using System.Collections.Generic;
using UnityEngine;

public class ContainerCube : BaseCube
{
    private bool _isEnterable = true;
    private bool _isLeavable = true;
    private CubeDetails _cachedCubeDetails = null;

    public ContainerCube(bool isActive = true) : base(isActive)
    {
        // Renderer = new ContainerCubeRenderer()
        // RegisterComponent(new CubeGrid(rowCount, columnCount));
    }

    public override void Init(CubeDetails cubeDetails)
    {
        var childCubeIDsGridSize = cubeDetails.GridSize;
        RegisterComponent(new CubeGrid(childCubeIDsGridSize.x, childCubeIDsGridSize.y));
        base.Init(cubeDetails);
        _cachedCubeDetails = cubeDetails;
        SceneEventsHub.Instance.AddListener(GameEvent.Cube_StartInitRelations, (Action<CubesInitResult>)InitRelations);
    }

    private void InitRelations(CubesInitResult cubesInitResult)
    {
        if (_cachedCubeDetails == null)
        {
            Debug.LogWarning($"{DebugPrefix} Cube details is missing, cannot init relations!");
            return;
        }

        
    }
}
