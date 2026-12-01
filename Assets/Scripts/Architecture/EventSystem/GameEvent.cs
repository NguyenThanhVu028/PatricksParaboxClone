public enum GameEvent
{
    // System Events
    Update,
    LateUpdate,
    FixedUpdate,
    PreRender,
    Render,
    QuitGame,

    // Gameplay Events
    OpenNormalLevel,
    OpenCustomLevel,
    CubesInitStarts,
    CubesInitEnds,
    CubeStartMove,
    CubeStay,
    EveryCubeSettled,
    LevelFinish
}
