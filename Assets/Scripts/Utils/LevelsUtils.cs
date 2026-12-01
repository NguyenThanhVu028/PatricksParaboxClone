using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class LevelsUtils
{
    private const string _levelPrefix = "Level-";
    public static readonly string DefaultCustomLevelsDirectory = "CustomLevels";
    public static string CustomLevelsPath = null;

    public static TextAsset GetLevel(int level)
    {
        string levelName = _levelPrefix + level.ToString();
        return ResourcesUtils.Load<TextAsset>(ResourceType.Levels, levelName);

    }

    public static TextAsset GetCustomLevel(string levelName)
    {
        string filePath = CustomLevelsPath ?? Path.Combine(Application.persistentDataPath, DefaultCustomLevelsDirectory);
        filePath = Path.Combine(filePath, levelName);
        if (!File.Exists(filePath))
        {
            Debug.LogWarning($"{_levelPrefix} Custom level: {levelName} does not exist");
            return null;
        }

        return new TextAsset(File.ReadAllText(filePath))
        {
            name = Path.GetFileNameWithoutExtension(filePath)
        };
    }

    public static List<TextAsset> GetAllLevels()
    {
        return ResourcesUtils.LoadAll<TextAsset>(ResourceType.Levels).ToList();
    }

    public static List<TextAsset> GetAllCustomLevels()
    {
        List<TextAsset> assets = new();
        string folderPath = Path.Combine(Application.persistentDataPath, DefaultCustomLevelsDirectory);
        string[] files = Directory.GetFiles(folderPath, "*.txt");

        foreach (string filePath in files)
        {
            string content = File.ReadAllText(filePath);

            TextAsset asset = new TextAsset(content)
            {
                name = Path.GetFileNameWithoutExtension(filePath)
            };

            assets.Add(asset);
        }

        return assets;
    }
}
