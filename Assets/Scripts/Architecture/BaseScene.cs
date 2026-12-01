using UnityEngine;

public abstract class BaseScene
{
    protected string DebugPrefix
    {
        get => "[" + GetType().ToString() + "]";
    }

    public abstract void Activate(object param = null);
    public abstract void Deactivate(object param = null);

}
