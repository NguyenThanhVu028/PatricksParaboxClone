using UnityEngine;

public class GameplayScene : BaseScene
{

    public override void Activate(object param = null)
    {
        TextAsset levelAsset = null;
        if (param is int levelNumber)
        {
            levelAsset = LevelsUtils.GetLevel(levelNumber);
        }
        else if (param is string levelName)
        {
            levelAsset = LevelsUtils.GetCustomLevel(levelName);
        }
        else
        {
            Debug.LogWarning($"{DebugPrefix} Cannot open scene, wrong param!");
            return;
        }

        if (levelAsset == null)
        {
            Debug.LogWarning($"{DebugPrefix} Cannot get level!");
            return;
        }

        LevelDetails levelDetails = LevelDesignCompiler.CompileToLevelDetailsFromAsset(levelAsset);
    }

    public void Deactivate()
    {

    }

    public override void Deactivate(object param = null)
    {
        throw new System.NotImplementedException();
    }
}
