using System;
using TMPro;
using UnityEngine;

public class TimerManager : MonoBehaviour, InterfaceGameStateListener
{

    [Header("Elements")]
    [SerializeField] private TextMeshProUGUI timerText;
    private int currentTimer; 

    private void Awake()
    {
        LevelManager.levelSpawned += OnLevelSpawned; 
    }

    private void OnDestroy()
    {
        LevelManager.levelSpawned -= OnLevelSpawned; 
    }

    private void OnLevelSpawned(Level level)
    {
        currentTimer = level.Duration;
        UpdateTimerText();

        StartTimer();
    }

    private void StartTimer()
    {
        InvokeRepeating("UpdateTimer", 0, 1);
    }

    private void UpdateTimer ( )
    {
        currentTimer--;
        UpdateTimerText();

        if (currentTimer <= 0)
            TimerFinished();
    }

    private void UpdateTimerText()
    {
        timerText.text = SecondsToString(currentTimer);
    }

    private void TimerFinished()
    {
        GameManager.instance.SetGameState(EnumGameState.GAMEOVER);
        CancelInvoke("UpdateTimer");
    }

    private string SecondsToString(int seconds)
    {
        return TimeSpan.FromSeconds(seconds).ToString().Substring(3);
    }

    public void GameStateChangedCallBack(EnumGameState gameState)
    {
        if (gameState == EnumGameState.LEVELCOMPLETE || gameState == EnumGameState.GAMEOVER)
            StopTimer();
    }

    private void StopTimer ( )
    {
        CancelInvoke("UpdateTimer");
    }

}
