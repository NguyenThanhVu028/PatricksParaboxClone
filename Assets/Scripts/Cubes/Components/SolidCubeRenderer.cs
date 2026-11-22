using System;
using UnityEngine;

public class SolidCubeRenderer : BaseCubeRenderer
{
    protected override string DebugPrefix
    {
        get => "[SolidCubeRenderer]";
    }

    protected override void DrawOptionals(float minSortingOrder, float maxSortingOrder, Rect rect, float exposure, Rect? scissorRect)
    {
        RecursiveCamera.Instance?.AddRenderCall(new RecursiveCamera.RenderCall()
        {
            SortingOrder = minSortingOrder,
            Callback = () =>
            {
                DrawBase(rect, exposure, scissorRect);
            }
        });
    }

    public void DrawBase(Rect rect, float exposure = 0, Rect? scissorRect = null)
    {
        RenderingUtils.RenderMesh(new RenderingUtils.RenderRequestData()
        {
            Mesh = _cachedMesh,
            Material = _cachedMaterial,
            Texture = _cachedTexturePack.GetTexture(TextureName.Cube_SolidCube).GetTexture(),
            Rect = rect,
            Exposure = exposure,
            worldSpaceScissorRect = scissorRect,
            Color = _cachedColorPalette != null ? _cachedColorPalette.GetColor((ThisObject as BaseCube).Color) : Color.white,
        });

    }
}
