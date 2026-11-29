using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager; 
    [SerializeField] private TMP_Text _enemyCountText; 
    [SerializeField] private GameObject _resultPanel; 
    [SerializeField] private TMP_Text _resultText;

    private void OnEnable()
    {
        _gameManager.EnemyCountChanged += UpdateEnemyCount;
        _gameManager.GameStateChanged += ShowResult;
    }

    private void OnDisable()
    {
        _gameManager.EnemyCountChanged -= UpdateEnemyCount;
        _gameManager.GameStateChanged -= ShowResult;
    }

    private void UpdateEnemyCount(int count)
    {
        _enemyCountText.text = $"Enemies Remaining: {count} ";
    }

    private void Start()
    {
        _resultPanel.SetActive(false);
        UpdateEnemyCount(_gameManager.RemainingEnemies);
        ShowResult(_gameManager.CurrentState);
    }


    private void ShowResult(GameState state)
    {
        if (state == GameState.Playing) return;

        if (state == GameState.Win)
        {
            _resultText.text = "VICTORY";
        }
        else
        {
            _resultText.text = "GAME OVER";
        }

        _resultPanel.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
