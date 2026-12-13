using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlayerHealth : MonoBehaviour, IInventoryHealthSource, IDamageable
{
    [SerializeField, Min(1)] private int maxHealth = 100;
    private int localDamage;
    private int missingHealth
    {
        get => CompareTag("Player") ? GameSession.PlayerDamage : localDamage;
        set
        {
            if (CompareTag("Player")) GameSession.PlayerDamage = value;
            else localDamage = value;
        }
    }

    public int MaxHealth => Mathf.Max(1, maxHealth);
    public int CurrentHealth => MaxHealth - Mathf.Min(missingHealth, MaxHealth);
    public float HealthFraction => (float)CurrentHealth / MaxHealth;
    public event Action HealthChanged;

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || CurrentHealth == 0) return;
        missingHealth += Mathf.Min(amount, CurrentHealth);
        HealthChanged?.Invoke();
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || CurrentHealth == MaxHealth) return;
        missingHealth = Mathf.Max(0, MaxHealth - CurrentHealth - amount);
        HealthChanged?.Invoke();
    }
}
