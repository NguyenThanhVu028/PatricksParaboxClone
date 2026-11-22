using UnityEngine;

public class PlayerButton : TriggerButton
{
    public PlayerButton(bool isActive = true) : base(isActive)
    {
        Renderer = new TriggerButtonRenderer(TextureName.Cube_PlayerButton);
    }

    public override void Init(CubeDetails cubeDetails)
    {
        base.Init(cubeDetails);
    }
}
