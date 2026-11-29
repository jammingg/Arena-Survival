using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Health _health;
    [SerializeField] private Slider _slider;

    private void OnEnable()
    {
        _health.HealthChanged += UpdateHealthBar;
    }

    private void UpdateHealthBar(float current, float max)
    {
        _slider.maxValue = max;
        _slider.value = current;
    }

    private void OnDisable()
    {
        _health.HealthChanged -= UpdateHealthBar;
    }

    private void Start()
    {
        UpdateHealthBar(_health.CurrentHealth, _health.MaxHealth);
    }
}
