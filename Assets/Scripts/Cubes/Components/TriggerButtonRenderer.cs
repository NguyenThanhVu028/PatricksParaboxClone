using UnityEngine;

public class TriggerButtonRenderer : BaseCubeRenderer
{
    protected float _maxOpacity = 0.3f;
    protected float _minOpacity = 0.1f;
    protected float _glowTime = 1.0f;
    protected float _settleTime = 1.0f;
    protected TextureName _textureName;

    public TriggerButtonRenderer(TextureName textureName)
    {
        _textureName = textureName;
    }

    public override void Render(float minSortingOrder, float maxSortingOrder, Rect rect)
    {
        if (!CacheAssets())
        {
            return;
        }

        float totalDuration = _glowTime + _settleTime;
        float elapsedTime = Time.timeSinceLevelLoad % totalDuration;
        float opacity = _minOpacity;

        if (elapsedTime < _glowTime)
        {
            opacity = (1.0f - Mathf.Abs(_glowTime * 0.5f - elapsedTime) / (_glowTime * 0.5f)) * (_maxOpacity - _minOpacity) + _minOpacity;
        }

        RecursiveCamera.Instance?.AddRenderCall(new RecursiveCamera.RenderCall()
        {
            SortingOrder = minSortingOrder,
            Callback = () =>
            {
                DrawBase(rect, opacity);
            }
        });
    }

    protected override bool CacheMaterial()
    {
        if (_cachedMaterial == null)
        {
            _cachedMaterial = ResourcesUtils.Load<Material>(ResourceType.Materials, GameConfigs.NormalCubeMaterialName);
        }

        if (_cachedMaterial == null)
        {
            Debug.LogWarning($"{DebugPrefix} No Material found!");
            return false;
        }

        return true;
    }

    private void DrawBase(Rect rect, float opacity)
    {
        Color color = _cachedColorPalette != null ? _cachedColorPalette.GetColor((ThisObject as BaseCube).Color) : Color.white;
        color.a = opacity;

        RenderingUtils.RenderMesh(new RenderingUtils.RenderRequestData()
        {
            Mesh = _cachedMesh,
            Material = _cachedMaterial,
            Texture = _cachedTexturePack.GetTexture(_textureName).GetTexture(),
            Rect = rect,
            Color = color
        });
    }
}
