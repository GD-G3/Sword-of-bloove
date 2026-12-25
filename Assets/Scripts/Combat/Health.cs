using System;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 30f;
    [Tooltip("Desmarcar en el jugador: al morir no desaparece")]
    [SerializeField] private bool destroyOnDeath = true;
    [Tooltip("Espera antes de desaparecer, para que se vea la animación de muerte")]
    [SerializeField] private float destroyDelay = 0f;

    public event Action Damaged;
    public event Action Died;
    public bool IsDead => CurrentHealth <= 0f;

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;

        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0f);
        Debug.Log($"{name} recibió {amount} de daño ({CurrentHealth}/{maxHealth})");

        if (!IsDead)
        {
            Damaged?.Invoke();
            return;
        }

        Died?.Invoke();
        if (destroyOnDeath)
            Destroy(gameObject, destroyDelay);
    }
}
