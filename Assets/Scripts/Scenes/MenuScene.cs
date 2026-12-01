using System.Collections.Generic;
using UnityEngine;

public class MenuScene : BaseScene
{
    public override void Activate(object openFromGameplay = null)
    {
        if (openFromGameplay is not bool isOpenFromGameplay)
        {
            Debug.LogWarning($"{DebugPrefix} Cannot open scene, wrong param!");
            return;
        }

        // Teleport player to the last played level group
        if (isOpenFromGameplay)
        {
            OpenIntroScreen();
            return;
        }

        
    }

    public override void Deactivate(object param = null)
    {
    }

    private void OpenIntroScreen()
    {

    }
}
