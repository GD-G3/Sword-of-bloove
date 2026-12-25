using UnityEngine;

/// <summary>
/// Conecta al jugador con su Animator Controller (Assets/Animator/Caballero)
/// </summary>
[RequireComponent(typeof(Animator), typeof(PlayerMovement))]
public class PlayerAnimator : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private PlayerMovement movement;
    private PlayerAttack attack;
    private PlayerDefense defense;
    private PlayerParry parry;
    private AbilityCaster caster;
    private Health health;

    private bool wasAttacking, wasDefending, wasParrying;
    private float lastFireCooldown;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        attack = GetComponent<PlayerAttack>();
        defense = GetComponent<PlayerDefense>();
        parry = GetComponent<PlayerParry>();
        caster = GetComponent<AbilityCaster>();
        health = GetComponent<Health>();
        if (health != null) health.Damaged += OnDamaged;
    }

    private void OnDestroy()
    {
        if (health != null) health.Damaged -= OnDamaged;
    }

    private void LateUpdate()
    {
        // El que está más abajo se dibuja delante
        sr.sortingOrder = -Mathf.RoundToInt(transform.position.y * 100f);
        if (health != null && health.IsDead) return;

        // Durante una acción no cambia de dirección
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        bool moving = state.IsName("reposo") || state.IsName("caminar") || state.IsName("correr");
        if (moving || state.IsName("cubrir"))
            Face(movement.FacingDirection);

        animator.SetFloat("Velocidad", rb.linearVelocity.magnitude);

        bool attacking = attack.IsAttacking;
        bool defending = defense.IsDefending;
        bool parrying = parry.IsParrying;
        float fireCooldown = caster.GetCooldownPercent(0);

        if (parrying && !wasParrying)
        {
            // Contraataque: desvío con la espada. Esquiva: rueda hacia donde sale
            Play(parry.IsCountering ? "parry" : "rodar", parry.IsCountering ? parry.CounterDirection : movement.FacingDirection);
        }
        else if (!parrying)
        {
            if (defending && (!wasDefending || moving)) Play("cubrir", movement.FacingDirection);
            else if (attacking && !wasAttacking) Play("atacar", movement.FacingDirection);
            else if (fireCooldown > lastFireCooldown + 0.01f) Play("fuego", movement.FacingDirection);
            else if (!defending && state.IsName("cubrir")) animator.Play("reposo", 0, 0f);
        }

        wasAttacking = attacking;
        wasDefending = defending;
        wasParrying = parrying;
        lastFireCooldown = fireCooldown;
    }

    private void Play(string animation, Vector2 direction)
    {
        Face(direction);
        animator.Play(animation, 0, 0f);
    }

    private void Face(Vector2 direction)
    {
        animator.SetFloat("DirX", direction.x);
        animator.SetFloat("DirY", direction.y);
    }

    private void OnDamaged() => animator.Play("recibir_golpe", 0, 0f);
}
