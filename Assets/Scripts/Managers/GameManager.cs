using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private const string _debugPrefix = "[GameManager]";
    private MenuScene _menuScene = null;
    private GameplayScene _gameplayScene = null;
    private void Start()
    {
        _menuScene = new();
        _gameplayScene = new();

        RecursiveCamera.Instance.Init();
        // Todo: MovementController.Instance.Init();

        SceneEventsHub.Instance.AddListener(GameEvent.Level_OpenNormal, (Action<int>)HandleOpenNormalLevel);
        SceneEventsHub.Instance.AddListener(GameEvent.Level_OpenCustom, (Action<string>)HandleOpenCustomLevel);

        _menuScene.Activate(false);
    }

    private void HandleOpenNormalLevel(int levelCount)
    {
        _menuScene.Deactivate();
        _gameplayScene.Activate(levelCount);
    }

    private void HandleOpenCustomLevel(string levelName)
    {
        _menuScene.Deactivate();
        _gameplayScene.Activate(levelName);
    }
}
