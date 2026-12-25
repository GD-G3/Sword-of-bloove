using UnityEngine;

public enum HitResult { Hit, Blocked, Parried }

/// <summary>
/// Punto único donde llegan los ataques físicos al jugador
/// </summary>
public class PlayerHitReceiver : MonoBehaviour
{
    private PlayerParry parry;
    private PlayerDefense defense;
    private Health health;

    public bool IsDead => health != null && health.IsDead;

    private void Awake()
    {
        parry = GetComponent<PlayerParry>();
        defense = GetComponent<PlayerDefense>();
        health = GetComponent<Health>();
    }

    public HitResult ReceivePhysicalHit(float damage = 0f)
    {
        if (parry != null && parry.IsParrying)
        {
            Debug.Log("Golpe esquivado");
            return HitResult.Parried;
        }

        if (defense != null && defense.IsDefending)
        {
            Debug.Log("Golpe bloqueado");
            return HitResult.Blocked;
        }

        Debug.Log("Daño recibido");
        if (health != null) health.TakeDamage(damage);
        return HitResult.Hit;
    }
}
