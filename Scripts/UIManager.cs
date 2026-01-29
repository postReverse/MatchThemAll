using UnityEngine;

public class UIManager : MonoBehaviour, InterfaceGameStateListener
{

    [Header("Panels")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private GameObject gameOverPanel;

    public void GameStateChangedCallBack(EnumGameState gameState)
    {
        
        menuPanel.SetActive(gameState == EnumGameState.MENU);
        gamePanel.SetActive(gameState == EnumGameState.GAME);
        levelCompletePanel.SetActive(gameState == EnumGameState.LEVELCOMPLETE);
        gameOverPanel.SetActive(gameState == EnumGameState.GAMEOVER);

    }

}
