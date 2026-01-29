using System;
using UnityEngine;


public class LevelManager : MonoBehaviour, InterfaceGameStateListener
{

    [Header("Datas")]
    [SerializeField] private Level[] levels;

    private const string levelKey = "Level";
    private int levelIndex;

    [Header("Settings")]
    private Level currentLevel;

    [Header("Action")]
    public static Action<Level> levelSpawned;

    private void Awake()
    {
        LoadData();
    }

    private void LoadData()
    {
        levelIndex = PlayerPrefs.GetInt(levelKey);
    }

    private void SaveData()
    {
        PlayerPrefs.SetInt(levelKey,levelIndex);
    }


    private void SpawnLevel()
    {

        transform.Clear();

        int validateLevelIndex = levelIndex % levels.Length;

        currentLevel = Instantiate(levels[validateLevelIndex], transform);

        levelSpawned?.Invoke(currentLevel);

    }

    public void GameStateChangedCallBack(EnumGameState gameState)
    {
        if ( gameState == EnumGameState.GAME)
            SpawnLevel();
        else if ( gameState == EnumGameState.LEVELCOMPLETE)
        {
            levelIndex++;
            SaveData();
        }
    }
}
