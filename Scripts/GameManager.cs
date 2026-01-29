using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance; 

    private EnumGameState gameState;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        SetGameState(EnumGameState.MENU);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetGameState(EnumGameState gameState)
    {

        this.gameState = gameState;
        IEnumerable<InterfaceGameStateListener> gamestateListeners
            = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)
            .OfType<InterfaceGameStateListener>();

        foreach(InterfaceGameStateListener dependency in gamestateListeners )
            dependency.GameStateChangedCallBack(gameState);


    }

    public void StartGame()
    {
        SetGameState(EnumGameState.GAME);
    }

    public void NextButtonCallBack()
    {
        SceneManager.LoadScene(0);
    }

    public void RetryButtonCallBack()
    {
        SceneManager.LoadScene(0);
    }

    public bool isGame() => gameState == EnumGameState.GAME;
}
