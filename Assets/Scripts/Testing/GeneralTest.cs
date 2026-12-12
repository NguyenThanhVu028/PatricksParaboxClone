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

        SceneEventsHub.Instance.AddListener(GameEvent.Cube_EndInit, (Action<CubesInitResult>)ReceiveCubeInitEnds);
        CubesInitializer.InitCubesAndRelations(levelDetails);
    }

    private void ReceiveCubeInitEnds(CubesInitResult cubesInitResult)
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

    [ContextMenu("Test component - object life cycle")]
    public void TestLifCycle()
    {
        Debug.Log("Create Test Object");
        TestObject testObject = new(true);
        Debug.Log("Object created");
        Debug.Log("Try add component after init");
        testObject.RegisterComponent(new TestComponent());
        Debug.Log("Component added");
        Debug.Log("Active false");
        testObject.IsActive = false;
        Debug.Log("Active true");
        testObject.IsActive = true;
    }

    private class TestObject : MyObject
    {
        public TestObject(bool isActive = true) : base(isActive)
        {
            Debug.Log("Add component within Init");
            RegisterComponent(new TestComponent());
            Debug.Log("Component added");
        }


    }

    private class TestComponent : MyComponent
    {
        private static int _componentCount = 0;
        private int _myCount;

        public TestComponent()
        {
            _myCount = ++_componentCount;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Debug.Log($"{_myCount}: OnEnable");
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Debug.Log($"{_myCount}: OnDisable");
        }

        protected override void OnStart()
        {
            base.OnStart();
            Debug.Log($"{_myCount}: OnStart");
        }
    }
}
