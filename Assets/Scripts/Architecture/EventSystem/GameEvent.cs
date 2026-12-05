public enum GameEvent
{
    // System Events
    LifeCycle_Update,
    LifeCycle_LateUpdate,
    LifeCycle_FixedUpdate,
    Graphics_PreRender,
    Graphics_Render,

    // Inputs
    Input_Movement,

    // Gameplay Events
    Level_OpenNormal,
    Level_OpenCustom,
    Cube_InitStart,
    Cube_InitEnd,
    Cube_StartMove,
    Cube_Stay,
    Cube_AllSettled,
    Game_Finish,
    Game_Quit,
}
