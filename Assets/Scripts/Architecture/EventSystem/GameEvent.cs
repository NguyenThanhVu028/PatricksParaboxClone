public enum GameEvent
{
    // System Events
    LifeCycle_Update,
    LifeCycle_LateUpdate,
    LifeCycle_FixedUpdate,
    Graphics_PreRender,
    Graphics_Render,

    // Inputs
    Input_Move,
    Input_Quit,

    // Gameplay Events
    Level_OpenNormal,
    Level_OpenCustom,

    Cube_StartInit,
    Cube_StartInitRelations,
    Cube_EndInit,
    Cube_StartMove,
    Cube_Stay,
    Cube_AllSettled,

    GameStart,
    Game_Finish
}
