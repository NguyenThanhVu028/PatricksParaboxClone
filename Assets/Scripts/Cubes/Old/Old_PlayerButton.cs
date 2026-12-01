using UnityEngine;

public class Old_PlayerButton : Old_TriggerButton
{
    [SerializeField] string buttonActivatedAudioID = "Button Activated";
    [SerializeField] string buttonDeactivatedAudioID = "Button Deactivated";
    private bool hasAssignedToGameManager = false;

    private void Update()
    {
        if (parent != null && parent.ChildGrid != null && parent.ChildGrid.CheckValidGridPosition(positionInParent.x, positionInParent.y))
        {
            var targetCube = parent.ChildCubes[positionInParent.x, positionInParent.y];
            if (targetCube.Cube != null)
            {
                if (targetCube.Cube.IsPlayer && !isActivated)
                {
                    OnActivated();
                }
                if (!targetCube.Cube.IsPlayer && isActivated)
                {
                    OnDeactivated();
                }
            }
            else
            {
                if (isActivated)
                {
                    OnDeactivated();
                }
            }
        }
    }

    protected override void OnActivated()
    {

        if (Old_GameManager.Instance != null) Old_GameManager.Instance.AnnouncePlayerButtonActivated();
        if (SoundsManager.Instance != null) SoundsManager.Instance.PlaySFX(buttonActivatedAudioID);
        base.OnActivated();
    }

    protected override void OnDeactivated()
    {
        if (Old_GameManager.Instance != null) Old_GameManager.Instance.AnnouncePlayerButtonDeactivated();
        if (SoundsManager.Instance != null) SoundsManager.Instance.PlaySFX(buttonDeactivatedAudioID);
        base.OnDeactivated();
    }

    public override void Init()
    {
        if (Old_GameManager.Instance != null)
        {
            Old_GameManager.Instance.AssignPlayerButton();
            hasAssignedToGameManager = true;
        }

        base.Init();
    }

    private void OnDisable()
    {
        if (Old_GameManager.Instance != null && hasAssignedToGameManager)
        {
            Old_GameManager.Instance.UnAssignPlayerButton();
            hasAssignedToGameManager = false;
        }
    }
}
