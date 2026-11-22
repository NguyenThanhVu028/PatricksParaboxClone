using UnityEngine.SceneManagement;

public class SceneEventsHub : EventPublisher
{
    private static SceneEventsHub _instance = null;

    public static SceneEventsHub Instance
    {
        get
        {
            if (_instance == null)
            {
                SceneManager.sceneUnloaded += OnSceneUnload;
                _instance = new();
            }

            return _instance;
        }
    }

    private static void OnSceneUnload(Scene scene)
    {
        // Refresh the instance after each scene
        _instance = null;
        SceneManager.sceneUnloaded -= OnSceneUnload;
    }
}
