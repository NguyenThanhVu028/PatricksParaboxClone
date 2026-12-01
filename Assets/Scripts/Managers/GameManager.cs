using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private MenuScene _menuManager = null;
    private GameplayScene _gameplayManager = null;
    private void Start()
    {
        _menuManager = new();
        _gameplayManager = new();

        RecursiveCamera.Instance.Init();
        // Todo: MovementController.Instance.Init();

        SceneEventsHub.Instance.AddListener(GameEvent.OpenNormalLevel, (Action<int>)HandleOpenNormalLevel);
        SceneEventsHub.Instance.AddListener(GameEvent.OpenCustomLevel, (Action<string>)HandleOpenCustomLevel);


    }

    private void HandleOpenNormalLevel(int levelCount)
    {

    }

    private void HandleOpenCustomLevel(string levelName)
    {

    }
}
