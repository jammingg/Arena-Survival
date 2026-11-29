using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField, Min(1f)] private float _maxHealth = 100f;
    [SerializeField, Min(0f)] private float _currentHealth;

    // Property
    public float MaxHealth => _maxHealth;
    public float CurrentHealth => _currentHealth;
    public bool IsDead => _currentHealth <= 0;

    public event Action<float, float> HealthChanged;
    public event Action Died;
    private void Awake()
    {
        Initialize(_maxHealth);
    }

    public void Initialize(float maxHealth)
    {
        if (maxHealth <= 0f)
        {
            throw new ArgumentOutOfRangeException(nameof(maxHealth), "Maximum health must be greater than zero.");
        }
        _maxHealth = maxHealth;
        _currentHealth = _maxHealth;

        HealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    // Encapsulation
    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;
        _currentHealth = Mathf.Max(0f, _currentHealth - amount);
        HealthChanged?.Invoke(_currentHealth, _maxHealth);
        if (IsDead)
        {
            Died?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;
        _currentHealth = Mathf.Min(_maxHealth, _currentHealth + amount);
        HealthChanged?.Invoke(_currentHealth, _maxHealth);
    }
}
