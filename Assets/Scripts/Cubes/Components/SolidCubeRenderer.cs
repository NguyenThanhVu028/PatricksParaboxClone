using System;
using UnityEngine;

public class SolidCubeRenderer : BaseCubeRenderer
{
    protected override string DebugPrefix
    {
        get => "[SolidCubeRenderer]";
    }

    public override void Render(float minSortingOrder, float maxSortingOrder, Rect rect)
    {
        if (!CacheAssets())
        {
            return;
        }

        RecursiveCamera.Instance?.AddRenderCall(new RecursiveCamera.RenderCall()
        {
            SortingOrder = minSortingOrder,
            Callback = () =>
            {
                DrawBase(rect);
            }
        });
    }

    public void DrawBase(Rect rect)
    {
        RenderingUtils.RenderMesh(new RenderingUtils.RenderRequestData()
        {
            Mesh = _cachedMesh,
            Material = _cachedMaterial,
            Texture = _cachedTexturePack.GetTexture(TextureName.Cube_SolidCube).GetTexture(),
            Rect = rect,
            Color = _cachedColorPalette != null ? _cachedColorPalette.GetColor((ThisObject as BaseCube).Color) : Color.white,
        });

    }
}
