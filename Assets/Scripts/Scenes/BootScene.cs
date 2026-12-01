using PrimeTween;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BootScene : MonoBehaviour
{
    private const float _minLoadTime = 1.0f;
    private const string _gameSceneName = "GameScene";

    private void Start()
    {
        CubesManager.New();
        RecursiveCamera.New();
        // CubeMovementManager.New();

        SaveAndLoadUtils.LoadData();

        Tween.Delay(_minLoadTime, LoadGameScene);
    }

    private void LoadGameScene()
    {
        SceneManager.LoadSceneAsync(_gameSceneName);
    }
}
