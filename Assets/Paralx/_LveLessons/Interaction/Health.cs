using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;

    [SerializeField] private bool isPlayer = false;

    private int _currentHealth;

    public Action OnDamaged;
    public Action OnDie;

    private void Start()
    {
        if (isPlayer)
        {
            maxHealth = PlayerPrefs.GetInt("MaxHealth", maxHealth);
        }

        _currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (_currentHealth <= 0) return;

        _currentHealth -= damage;
        OnDamaged?.Invoke();

        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            OnDie?.Invoke();
        }

        Debug.Log("Health: " + _currentHealth);
    }

    public bool IsAlive()
    {
        return _currentHealth > 0;
    }
}