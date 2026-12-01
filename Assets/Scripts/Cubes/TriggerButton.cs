using System;
using UnityEngine;

public class TriggerButton : BaseCube
{
    protected BaseCube _triggerCube;

    public TriggerButton(bool isActive) : base(isActive)
    {

    }

    public override void Init(CubeDetails cubeDetails)
    {
        _cubeState = CubeState.Static;
        _color = ColorType.White;
        _isPlayer = _isPossessable = _isSecondaryPlayer = false;

        // Dont have to remove when destroyed since the event hubs already clear invalid listeners
        // Detect cubes only when receives the events, dont have to check every single frame
        SceneEventsHub.Instance.AddListener(GameEvent.CubeStay, (Action<BaseCube>)HandleCubeStay);
        SceneEventsHub.Instance.AddListener(GameEvent.CubeStartMove, (Action<BaseCube>)HandleCubeStartMove);
    }

    protected virtual void HandleCubeStay(BaseCube baseCube)
    {

    }

    protected virtual void HandleCubeStartMove(BaseCube baseCube)
    {

    }

    protected virtual void OnCubeDetected()
    {

    }

    protected virtual void OnCubeLeave()
    {

    }
}
