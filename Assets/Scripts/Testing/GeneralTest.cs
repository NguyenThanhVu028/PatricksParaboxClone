using System;
using UnityEngine;

public class GeneralTest : MonoBehaviour
{
    [SerializeField] private int _testMultipleCubeCount = 1;

    [SerializeField] private int _testLevelInit = 1;

    [ContextMenu("Test Solid Cube")]
    public void TestSolidCube()
    {
        RecursiveCamera.Instance.SingleTargetCube = new SolidCube();
        RecursiveCamera.Instance.StartRendering();
    }

    [ContextMenu("Test Multiple Cubes Render")]
    public void TestMultipleCubesRender()
    {
        RecursiveCamera.Instance.RenderMode = RecursiveCamera.CameraRenderMode.MultiCubes;
        RecursiveCamera.Instance.ClearAllCubesToRender();
        for (int i = 0; i < _testMultipleCubeCount; i++)
        {
            RecursiveCamera.Instance.AddCubeToRender(new PlayerButton());
        }
        // RecursiveCamera.Instance.AddCubeToRender(new SolidCube());
        // RecursiveCamera.Instance.AddCubeToRender(new SolidCube());
        // RecursiveCamera.Instance.AddCubeToRender(new SolidCube());
        // RecursiveCamera.Instance.AddCubeToRender(new SolidCube());
        // RecursiveCamera.Instance.AddCubeToRender(new SolidCube());
        // RecursiveCamera.Instance.AddCubeToRender(new SolidCube());
        RecursiveCamera.Instance.StartRendering();
    }

    [ContextMenu("Test Cube Initialization")]
    public void TestInitializeCubes()
    {
        TextAsset levelAsset = LevelsUtils.GetLevel(_testLevelInit);
        LevelDetails levelDetails = LevelDesignCompiler.CompileToLevelDetailsFromAsset(levelAsset);

        SceneEventsHub.Instance.AddListener(GameEvent.Cube_InitEnd, (Action<CubesInitializer.CubesInitResult>)ReceiveCubeInitEnds);
        CubesInitializer.InitCubesAndRelations(levelDetails);
    }

    private void ReceiveCubeInitEnds(CubesInitializer.CubesInitResult cubesInitResult)
    {
        Debug.Log($"Init: {cubesInitResult.SpawnedCubes.Count} cubes");
    }

    [ContextMenu("Test Listen Global Event")]
    public void TestListenGlobalEvent()
    {
        Debug.Log($"Start listening for {GameEvent.Graphics_PreRender}");
        GlobalEventsHub.Instance.AddListener(GameEvent.Graphics_PreRender, (Action)TestListener);
        Debug.Log($"Start emitting {GameEvent.Graphics_PreRender}");
        GlobalEventsHub.Instance.InvokeEvent(GameEvent.Graphics_PreRender);
    }

    public void TestListener()
    {
        Debug.Log("I am a global event listener");
    }

    [ContextMenu("Test Remove Global Event")]
    public void TestRemoveGlobalEvent()
    {
        Debug.Log($"Start removing from {GameEvent.Graphics_PreRender}");
        GlobalEventsHub.Instance.RemoveListener(GameEvent.Graphics_PreRender, (Action)TestListener);
    }
}
