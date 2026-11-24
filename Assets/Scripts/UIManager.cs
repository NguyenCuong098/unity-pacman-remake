using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject readyUI;
    [SerializeField] private GameObject gameWonUI;
    [SerializeField] private GameObject gameOverUI;

    private GameManager.GameState gameState;

    private void Start()
    {
        gameState = GameManager.Instance.GetGameState();

        GameManager.Instance.OnGameStateChanged += GameManager_OnGameStateChanged;

        ShowUIPanel();
    }

    private void GameManager_OnGameStateChanged(object sender, GameManager.OnGameStateChangedEventArgs e)
    {
        gameState = e.gameState;

        ShowUIPanel();
    }

    private void ShowUIPanel()
    {
        HideAllUIPanel();

        switch(gameState)
        {
            case GameManager.GameState.WaitingToStart:
                readyUI.SetActive(true);
                break;
            case GameManager.GameState.GameWon:
                gameWonUI.SetActive(true);
                break;
            case GameManager.GameState.GameOver:
                gameOverUI.SetActive(true);
                break;
        }
    }

    private void HideAllUIPanel()
    {
        readyUI.SetActive(false);
        gameWonUI.SetActive(false);
        gameOverUI.SetActive(false);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged -= GameManager_OnGameStateChanged;
        }
    }
}
