using System.Collections.Generic;
using UnityEngine;

public class BaseCubeRenderer : BaseRenderer
{
    public enum BaseLayer { Icons, SurfaceEffects, Optionals }
    protected readonly Dictionary<BaseLayer, Vector2> _layerSortingOrderRange = new()
    {
        {BaseLayer.Icons, new(0.75f, 1f)},
        {BaseLayer.SurfaceEffects, new(0.5f, 0.74f)},
        {BaseLayer.Optionals, new(0.0f, 0.49f)}
    };
    protected TexturePack _cachedTexturePack = null;
    protected ColorPalette _cachedColorPalette = null;
    protected Material _cachedMaterial = null;
    protected Mesh _cachedMesh = null;

    public override void Render(float minSortingOrder, float maxSortingOrder, Rect rect, float exposure = 0, Rect? scissorRect = null)
    {
        if (!CacheAssets())
        {
            return;
        }

        DrawIcons(
            ConvertSortingOrder(_layerSortingOrderRange[BaseLayer.Icons].x, minSortingOrder, maxSortingOrder),
            ConvertSortingOrder(_layerSortingOrderRange[BaseLayer.Icons].y, minSortingOrder, maxSortingOrder),
            rect,
            exposure,
            scissorRect
            );
        DrawSurfaceEffects(
            ConvertSortingOrder(_layerSortingOrderRange[BaseLayer.SurfaceEffects].x, minSortingOrder, maxSortingOrder),
            ConvertSortingOrder(_layerSortingOrderRange[BaseLayer.SurfaceEffects].y, minSortingOrder, maxSortingOrder),
            rect,
            exposure,
            scissorRect
            );
        DrawOptionals(
            ConvertSortingOrder(_layerSortingOrderRange[BaseLayer.Optionals].x, minSortingOrder, maxSortingOrder),
            ConvertSortingOrder(_layerSortingOrderRange[BaseLayer.Optionals].y, minSortingOrder, maxSortingOrder),
            rect,
            exposure,
            scissorRect
            );
    }

    protected float ConvertSortingOrder(float localSortingOrder, float minSortingOrder, float maxSortingOrder)
    {
        if (maxSortingOrder <= minSortingOrder)
        {
            Debug.LogWarning($"{DebugPrefix} Max sorting order needs to be higher than min sorting order!");
            return 0;
        }

        return localSortingOrder * (maxSortingOrder - minSortingOrder) + minSortingOrder;
    }

    protected virtual bool CacheAssets()
    {
        if (!CacheTexturePack() ||
            !CacheMesh() ||
            !CacheMaterial() ||
            !CacheColorPalette())
        {
            return false;
        }

        return true;
    }

    protected virtual bool CacheTexturePack()
    {
        if (_cachedTexturePack == null)
        {
            _cachedTexturePack = ResourcesUtils.Load<TexturePack>(ResourceType.ScriptableObjects, GameConfigs.MainTexturePackName);
        }

        if (_cachedTexturePack == null)
        {
            Debug.LogWarning($"{DebugPrefix} No TexturePack found!");
            return false;
        }

        return true;
    }

    protected virtual bool CacheMesh()
    {
        if (_cachedMesh == null)
        {
            _cachedMesh = ResourcesUtils.Load<Mesh>(ResourceType.Meshes, GameConfigs.MainMeshName);
        }

        if (_cachedMesh == null)
        {
            Debug.LogWarning($"{DebugPrefix} No Mesh found!");
            return false;
        }

        return true;
    }

    protected virtual bool CacheMaterial()
    {
        if (_cachedMaterial == null)
        {
            _cachedMaterial = ResourcesUtils.Load<Material>(ResourceType.Materials, GameConfigs.OutlineCubeMaterialName);
        }

        if (_cachedMaterial == null)
        {
            Debug.LogWarning($"{DebugPrefix} No Material found!");
            return false;
        }

        return true;
    }

    protected virtual bool CacheColorPalette()
    {
        if (_cachedColorPalette == null)
        {
            _cachedColorPalette = ResourcesUtils.Load<ColorPalette>(ResourceType.ScriptableObjects, GameConfigs.MainColorPaletteName);
        }

        if (_cachedColorPalette == null)
        {
            Debug.LogWarning($"{DebugPrefix} No ColorPalette found!");
            return false;
        }

        return true;
    }

    protected virtual void DrawIcons(float minSortingOrder, float maxSortingOrder, Rect rect, float exposure = 0, Rect? scissorRect = null)
    {

    }

    protected virtual void DrawSurfaceEffects(float minSortingOrder, float maxSortingOrder, Rect rect, float exposure = 0, Rect? scissorRect = null)
    {

    }

    protected virtual void DrawOptionals(float minSortingOrder, float maxSortingOrder, Rect rect, float exposure = 0, Rect? scissorRect = null)
    {

    }
}
