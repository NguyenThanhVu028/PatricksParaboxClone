using System;

[Serializable]
public class GameData
{
    private string _lastPlayedLevelGroup = null;

    public string LastPlayedLevelGroup
    {
        get => _lastPlayedLevelGroup;
        set => _lastPlayedLevelGroup = value;
    }

    public void Reset()
    {
        _lastPlayedLevelGroup = null;
    }
}
