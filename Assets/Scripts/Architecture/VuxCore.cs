using UnityEngine;

public class VuxCore : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(this);
    }

    private void Start()
    {
        CustomRendererFeature.CustomRenderPass.OnPrepareExecuteCmd.AddListener(HandlePreRender);
        CustomRendererFeature.CustomRenderPass.OnExecuteCmd.AddListener(HandleRender);
    }

    private void OnDisable()
    {
        CustomRendererFeature.CustomRenderPass.OnPrepareExecuteCmd.RemoveListener(HandlePreRender);
        CustomRendererFeature.CustomRenderPass.OnExecuteCmd.RemoveListener(HandleRender);
    }

    private void Update()
    {
        //OnUpdate?.Invoke(Time.deltaTime);
        GlobalEventsHub.Instance.InvokeEvent(GameEvent.LifeCycle_Update, Time.deltaTime);
    }

    private void LateUpdate()
    {
        //OnLateUpdate?.Invoke(Time.deltaTime);
        GlobalEventsHub.Instance.InvokeEvent(GameEvent.LifeCycle_LateUpdate, Time.deltaTime);
    }

    private void FixedUpdate()
    {
        //OnFixedUpdate?.Invoke(Time.fixedDeltaTime);
        GlobalEventsHub.Instance.InvokeEvent(GameEvent.LifeCycle_FixedUpdate, Time.fixedDeltaTime);
    }

    private void HandlePreRender()
    {
        //OnPreRender?.Invoke();
        GlobalEventsHub.Instance.InvokeEvent(GameEvent.Graphics_PreRender);
    }

    private void HandleRender()
    {
        //OnRender?.Invoke();
        GlobalEventsHub.Instance.InvokeEvent(GameEvent.Graphics_Render);
    }

}
