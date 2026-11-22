using UnityEngine;

public class TriggerButton : BaseCube, IEventListener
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
        SceneEventsHub.Instance.AddListener(this, GameEvent.CubeStay);
        SceneEventsHub.Instance.AddListener(this, GameEvent.CubeStartMove);
    }

    public void ReceiveEvent(GameEvent eventName, object value)
    {
        switch (eventName)
        {
            case GameEvent.CubeStartMove:
                if (value is CubeStartMoveEventParam cubeStartMoveEventParam)
                {
                    HandleCubeStartMove(cubeStartMoveEventParam.Cube);
                }
                break;
            case GameEvent.CubeStay:
                if (value is CubeStayEventParam cubeStayEventParam)
                {
                    HandleCubeStay(cubeStayEventParam.Cube);
                }
                break;
        }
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
