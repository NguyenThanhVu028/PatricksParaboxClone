using System.Collections.Generic;
using UnityEngine;

public class ContainerCube : BaseCube
{
    private bool _isEnterable = true;
    private bool _isLeavable = true;

    public ContainerCube(bool isActive) : base(isActive)
    {
        // Renderer = new ContainerCubeRenderer()
        // RegisterComponent(new CubeGrid(rowCount, columnCount));
    }

    public override void Init(CubeDetails cubeDetails)
    {
        var childCubeIDsGridSize = cubeDetails.GridSize;
        RegisterComponent(new CubeGrid(childCubeIDsGridSize.x, childCubeIDsGridSize.y));
        base.Init(cubeDetails);
    }
}
