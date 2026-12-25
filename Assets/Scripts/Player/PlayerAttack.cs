
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float attackDuration = 0.8f;
    [Tooltip("Momento del golpe, desde que empieza el ataque")]
    [SerializeField] private float hitDelay = 0.5f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float range = 1.7f;
    [Tooltip("Ángulo del tajo hacia donde mira el jugador")]
    [SerializeField] private float angle = 140f;
    [SerializeField] private LayerMask targetLayers;

    private PlayerDefense defense;
    private PlayerMovement movement;
    private float attackTimer;
    private bool hitPending;
    private Vector2 attackDirection;

    public bool IsAttacking => attackTimer > 0f;

    private void Awake()
    {
        defense = GetComponent<PlayerDefense>();
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;

        if (hitPending && attackDuration - attackTimer >= Mathf.Min(hitDelay, attackDuration))
        {
            hitPending = false;
            Hit();
        }

        if (Keyboard.current == null) return;

        // No se puede atacar mientras se defiende
        if (defense != null && defense.IsDefending)
        {
            // Cubrirse cancela el ataque
            attackTimer = 0f;
            hitPending = false;
            return;
        }

        if (Keyboard.current.xKey.wasPressedThisFrame && !IsAttacking)
        {
            Attack();
        }
    }

    private void Attack()
    {
        // Activacion de la animación
        attackTimer = attackDuration;
        hitPending = true;
        attackDirection = movement.FacingDirection;
        Debug.Log("Ataque hecho");
    }

    // Daña a los que estén al alcance y al frente
    private void Hit()
    {
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, range, targetLayers))
        {
            Vector2 toTarget = hit.transform.position - transform.position;
            if (Vector2.Angle(attackDirection, toTarget) > angle / 2f) continue;

            if (hit.TryGetComponent(out IDamageable target))
                target.TakeDamage(damage);
        }
    }
}
