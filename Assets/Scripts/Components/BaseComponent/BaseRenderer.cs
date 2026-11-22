using UnityEngine;

public abstract class BaseRenderer : MyComponent
{
    public abstract void Render(float minSortingOrder, float maxSortingOrder, Rect rect, float exposure = 0, Rect? scissorRect = null);
}
