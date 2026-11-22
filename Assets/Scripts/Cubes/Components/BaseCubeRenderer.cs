using UnityEngine;

public class BaseCubeRenderer : BaseRenderer
{
    protected TexturePack _cachedTexturePack = null;
    protected ColorPalette _cachedColorPalette = null;
    protected Material _cachedMaterial = null;
    protected Mesh _cachedMesh = null;

    protected virtual string DebugPrefix { get; }

    public override void Render(float minSortingOrder, float maxSortingOrder, Rect rect)
    {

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
}
