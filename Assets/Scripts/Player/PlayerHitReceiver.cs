using UnityEngine;

public enum HitResult { Hit, Blocked, Parried }

/// <summary>
/// Punto único donde llegan los ataques físicos al jugador
/// </summary>
public class PlayerHitReceiver : MonoBehaviour
{
    [Tooltip("Estamina que gasta cada golpe bloqueado. Si no alcanza, el golpe entra")]
    [SerializeField] private float blockStaminaCost = 35f;

    private PlayerParry parry;
    private PlayerDefense defense;
    private Health health;
    private PlayerStamina stamina;

    public bool IsDead => health != null && health.IsDead;

    private void Awake()
    {
        parry = GetComponent<PlayerParry>();
        defense = GetComponent<PlayerDefense>();
        health = GetComponent<Health>();
        stamina = GetComponent<PlayerStamina>();
    }

    public HitResult ReceivePhysicalHit(float damage, Vector2 attacker)
    {
        if (parry != null && parry.IsParrying)
        {
            Debug.Log("Golpe esquivado");
            return HitResult.Parried;
        }

        if (defense != null && defense.Blocks(attacker) && (stamina == null || stamina.TryUse(blockStaminaCost)))
        {
            Debug.Log("Golpe bloqueado");
            return HitResult.Blocked;
        }

        Debug.Log("Daño recibido");
        if (health != null) health.TakeDamage(damage);
        return HitResult.Hit;
    }
}
