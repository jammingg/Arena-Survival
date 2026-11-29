using System;
using UnityEngine;

public enum GameState
{
    Playing,
    Win,
    Lose
}
public class GameManager : MonoBehaviour
{
    [SerializeField] private Health _playerHealth;
    [SerializeField] private PlayerController _player;
    [SerializeField] private float _fallLimit = -5f;
    private int _remainingEnemies = 0;
    private GameState _currentState = GameState.Playing;
    private bool _generationCompleted = false;

    // public properties
    public int RemainingEnemies => _remainingEnemies;
    public GameState CurrentState => _currentState;

    //events
    public event Action<int> EnemyCountChanged;
    public event Action<GameState> GameStateChanged;

    private void OnEnable()
    {
        _playerHealth.Died += OnPlayerDied;
    }

    private void OnDisable()
    {
        _playerHealth.Died -= OnPlayerDied;
    }

    // loss when player fall out the space
    private void Update()
    {
        if (_currentState != GameState.Playing) return;

        if (_player.transform.position.y < _fallLimit)
        {
            _playerHealth.TakeDamage(_playerHealth.CurrentHealth);
        }
    }

    private void OnPlayerDied()
    {
        EndGame(GameState.Lose);
    }

    public void RegisterEnemy(EnemyController enmyController)
    {
        enmyController.Health.Died += OnEnemyDied;
        _remainingEnemies++;

        EnemyCountChanged?.Invoke(_remainingEnemies);
    }

    private void OnEnemyDied()
    {
        _remainingEnemies--;
        EnemyCountChanged?.Invoke(_remainingEnemies);
        if (_generationCompleted && _remainingEnemies == 0) 
        {
            EndGame(GameState.Win);
        }
    }

    public void OnGenerationCompleted()
    {
        _generationCompleted = true;
        if (_remainingEnemies == 0)
        {
            Debug.LogWarning("No enemies were generated.");
        }
    }

    private void EndGame(GameState state)
    {
        if (_currentState != GameState.Playing) return;

        

        _player.Motor.Stop();
        _player.enabled = false;
        _player.Camera.UnlockCursor();

        _currentState = state;

        Time.timeScale = 0f;

        GameStateChanged?.Invoke(_currentState);
    }
}
