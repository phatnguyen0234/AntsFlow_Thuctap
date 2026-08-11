using UnityEngine;

public class LevelBuilder : MonoBehaviour
{
    [SerializeField] private QueueManager queueManager;
    [SerializeField] private MapManager mapManager;
    [SerializeField] private LevelData levelData;
    [SerializeField] private LevelCatalog levelDatabase;
    [SerializeField] private int currentLevelIndex;

    private void Awake()
    {
        BuildCurrentLevel();
    }
    public void BuildLevel(LevelData levelData)
    {
        if (levelData == null)
        {
            Debug.LogWarning("LevelBuilder: levelData is null.");
            return;
        }

        if (queueManager == null || mapManager == null)
        {
            Debug.LogWarning("LevelBuilder: missing manager reference.");
            return;
        }

        mapManager.BuildMap(levelData);
        mapManager.ApplyLayout(levelData);
        queueManager.BuildQueue(levelData.queueCards);
      
    }

    private void BuildCurrentLevel()
    {
        if (levelDatabase == null)
        {
            Debug.LogWarning("LevelBuilder: levelDatabase is null.");
            return;
        }

        if (levelDatabase.levels == null || levelDatabase.levels.Count == 0)
        {
            Debug.LogWarning("LevelBuilder: level list is empty.");
            return;
        }

        if (currentLevelIndex < 0 || currentLevelIndex >= levelDatabase.levels.Count)
        {
            currentLevelIndex = 0;
        }

        levelData = levelDatabase.levels[currentLevelIndex];

        BuildLevel(levelData);
    }

    public void RestartCurrentLevel()
    {
        BuildCurrentLevel();
    }

    public void LoadNextLevel()
    {
        if (levelDatabase == null)
        {
            Debug.LogWarning("LevelBuilder: levelDatabase is null.");
            return;
        }

        if (levelDatabase.levels == null || levelDatabase.levels.Count == 0)
        {
            Debug.LogWarning("LevelBuilder: level list is empty.");
            return;
        }

        currentLevelIndex++;

        if (currentLevelIndex >= levelDatabase.levels.Count)
        {
            currentLevelIndex = 0;
        }

        BuildCurrentLevel();
    }

    public int GetCurrentLevelIndex()
{
    return currentLevelIndex;
}
}